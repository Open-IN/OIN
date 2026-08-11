import os
import subprocess

import docker
from langchain_core.tools import tool


def _swarm_client() -> docker.DockerClient:
    return docker.DockerClient(
        base_url=os.environ["SWARM_MANAGER_URL"],
        tls=docker.tls.TLSConfig(
            ca_cert=os.environ["SWARM_TLS_CA"],
            client_cert=(os.environ["SWARM_TLS_CERT"], os.environ["SWARM_TLS_KEY"]),
            verify=True,
        ),
    )


@tool
def docker_build_tool(app_name: str, workspace_path: str) -> str:
    """Build a Docker image from the generated app workspace."""
    result = subprocess.run(
        ["docker", "build", "-t", f"custom_{app_name}:latest", "."],
        cwd=workspace_path,
        capture_output=True,
        text=True,
        timeout=120,
    )
    if result.returncode != 0:
        raise RuntimeError(f"Build failed:\n{result.stderr}")
    return f"Image custom_{app_name}:latest built successfully"


@tool
def docker_run_tool(app_name: str, domain: str, replicas: int = 1) -> str:
    """Deploy or wake a generated app as a Swarm service with Traefik routing labels.

    replicas=0 scales a project app to zero (idle); replicas=1 wakes it.
    Traefik picks up the labels automatically — no config reload needed.
    """
    client = _swarm_client()
    base_domain = domain or os.environ["APP_BASE_DOMAIN"]

    existing = client.services.list(filters={"name": app_name})
    if existing:
        existing[0].scale(replicas)
        action = "woken" if replicas > 0 else "scaled to zero"
        return f"{app_name} {action}"

    client.services.create(
        image=f"custom_{app_name}:latest",
        name=app_name,
        networks=["ai_platform_network"],
        constraints=["node.labels.role==build-worker"],
        resources={"Limits": {"NanoCPUs": 500_000_000, "MemoryBytes": 256 * 1024 * 1024}},
        mode=docker.types.ServiceMode("replicated", replicas=replicas),
        labels={
            "traefik.enable": "true",
            f"traefik.http.routers.{app_name}.rule": f"Host(`{app_name}.{base_domain}`)",
            f"traefik.http.routers.{app_name}.tls": "true",
            f"traefik.http.routers.{app_name}.tls.certresolver": "letsencrypt",
            f"traefik.http.services.{app_name}.loadbalancer.server.port": "3000",
        },
    )
    return f"{app_name} is live at https://{app_name}.{base_domain}" if replicas > 0 else f"{app_name} scaled to zero"


@tool
def docker_stop_tool(app_name: str) -> str:
    """Permanently remove a Swarm service and its routing. Used for sandbox TTL cleanup."""
    client = _swarm_client()
    services = client.services.list(filters={"name": app_name})
    if not services:
        return f"{app_name} not found — already removed"
    services[0].remove()
    return f"{app_name} service removed"
