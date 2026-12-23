import asyncio
import os
from contextlib import asynccontextmanager

from dotenv import load_dotenv
from fastapi import Depends, FastAPI, Header, HTTPException, status
from pydantic import BaseModel

from agent import build_agent
from llm_retry import LLMRetryExhaustedError

load_dotenv()

_semaphore = asyncio.Semaphore(int(os.getenv("MAX_CONCURRENT_BUILDS", "5")))
_SIDECAR_AUTH_TOKEN = os.getenv("SIDECAR_AUTH_TOKEN", "")


def _verify_auth(x_service_token: str = Header(...)):
    if x_service_token != _SIDECAR_AUTH_TOKEN:
        raise HTTPException(status_code=status.HTTP_401_UNAUTHORIZED, detail="Invalid service token")


@asynccontextmanager
async def lifespan(_app: FastAPI):
    yield


app = FastAPI(title="Deep Agents Sidecar", lifespan=lifespan)


class GenerateRequest(BaseModel):
    app_name: str
    prompt: str
    app_type: str  # "sandbox" | "project"
    user_id: str


class GenerateResponse(BaseModel):
    app_name: str
    url: str
    status: str


class ScaleRequest(BaseModel):
    replicas: int


@app.post("/generate", response_model=GenerateResponse, dependencies=[Depends(_verify_auth)])
async def generate(req: GenerateRequest):
    async with _semaphore:
        agent = await build_agent(req.app_type)
        try:
            await agent.ainvoke(
                {"messages": [{"role": "user", "content": req.prompt}]},
                config={"configurable": {"thread_id": req.app_name, "user_id": req.user_id}},
            )
        except LLMRetryExhaustedError:
            raise HTTPException(
                status_code=status.HTTP_503_SERVICE_UNAVAILABLE,
                detail="LLM provider unavailable; try again shortly",
                headers={"Retry-After": "30"},
            )
    url = f"https://{req.app_name}.{os.getenv('APP_BASE_DOMAIN')}"
    return GenerateResponse(app_name=req.app_name, url=url, status="running")


@app.get("/status/{app_name}", dependencies=[Depends(_verify_auth)])
async def get_status(app_name: str):
    import docker
    client = docker.DockerClient(
        base_url=os.getenv("SWARM_MANAGER_URL"),
        tls=_tls_config(),
    )
    services = client.services.list(filters={"name": app_name})
    if not services:
        return {"app_name": app_name, "status": "not_found"}
    svc = services[0]
    replicas = svc.attrs["Spec"]["Mode"]["Replicated"]["Replicas"]
    return {"app_name": app_name, "status": "running" if replicas > 0 else "idle", "replicas": replicas}


@app.post("/scale/{app_name}", dependencies=[Depends(_verify_auth)])
async def scale(app_name: str, req: ScaleRequest):
    import docker
    client = docker.DockerClient(
        base_url=os.getenv("SWARM_MANAGER_URL"),
        tls=_tls_config(),
    )
    services = client.services.list(filters={"name": app_name})
    if not services:
        raise HTTPException(status_code=404, detail="App not found")
    services[0].scale(req.replicas)
    return {"app_name": app_name, "replicas": req.replicas}


@app.get("/health")
async def health():
    return {"status": "ok"}


def _tls_config():
    import docker
    return docker.tls.TLSConfig(
        ca_cert=os.getenv("SWARM_TLS_CA"),
        client_cert=(os.getenv("SWARM_TLS_CERT"), os.getenv("SWARM_TLS_KEY")),
        verify=True,
    )
