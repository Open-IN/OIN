"""Applies retry_async around each model call (not around tool calls)."""
from langchain.agents.middleware import AgentMiddleware

from llm_retry import RetryPolicy, retry_async


class LLMRetryMiddleware(AgentMiddleware):
    def __init__(self, policy: RetryPolicy | None = None):
        super().__init__()
        self._policy = policy

    async def awrap_model_call(self, request, handler):
        return await retry_async(lambda: handler(request), policy=self._policy)
