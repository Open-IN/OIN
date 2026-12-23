import pytest

pytest.importorskip("langchain.agents.middleware")

from llm_retry import RetryPolicy
from llm_retry_middleware import LLMRetryMiddleware
from tests.test_llm_retry import FakeAPIError


@pytest.mark.asyncio
async def test_middleware_retries_handler():
    calls = {"n": 0}

    async def handler(request):
        calls["n"] += 1
        if calls["n"] < 3:
            raise FakeAPIError(429)
        return "response"

    mw = LLMRetryMiddleware(RetryPolicy(max_attempts=4, base_delay=0.0, max_delay=0.0))
    assert await mw.awrap_model_call(object(), handler) == "response"
    assert calls["n"] == 3
