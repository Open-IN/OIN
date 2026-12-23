import os

from deepagents import create_deep_agent
from langchain.chat_models import init_chat_model
from langgraph.checkpoint.postgres.aio import AsyncPostgresSaver

from llm_retry_middleware import LLMRetryMiddleware
from tools.docker_tools import docker_build_tool, docker_run_tool, docker_stop_tool
from tools.quota_tools import check_user_quota, record_build

_SYSTEM_PROMPT = (
    "You generate small web apps per user request. Write all files to the workspace path "
    "you are given, verify the app listens on port 3000, then call docker_build and docker_run. "
    "Never traverse outside your assigned workspace path. Always call check_user_quota before "
    "starting a build and record_build when complete."
)


async def build_agent(app_type: str):
    """
    Constructs a Deep Agents graph for the given app_type.
    interrupt_on policy branches on app_type — not the toolset:
      sandbox: pause before every shell execution (learner-generated code, no established trust)
      project: pause before edits to an already-deployed, previously-approved app
    """
    checkpointer = await AsyncPostgresSaver.from_conn_string(os.environ["POSTGRES_URL"])

    interrupt_on = (
        {"execute": True}
        if app_type == "sandbox"
        else {"execute": False, "edit_file": True}
    )

    # max_retries=0: the provider SDK's own retries would multiply with ours
    model = init_chat_model(
        os.getenv("DEEP_AGENTS_MODEL", "anthropic:claude-sonnet-4-6"),
        max_retries=0,
    )

    agent = create_deep_agent(
        model=model,
        tools=[docker_build_tool, docker_run_tool, docker_stop_tool, check_user_quota, record_build],
        system_prompt=_SYSTEM_PROMPT,
        interrupt_on=interrupt_on,
        middleware=[LLMRetryMiddleware()],
    )

    return agent.with_config(checkpointer=checkpointer)
