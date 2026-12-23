"""Retry with exponential backoff + full jitter for LLM calls."""
from __future__ import annotations

import asyncio
import logging
import os
import random
from dataclasses import dataclass
from typing import Awaitable, Callable, TypeVar

T = TypeVar("T")
log = logging.getLogger(__name__)

# Mirrors the Anthropic SDK's own retry rules (_should_retry): 408 request timeout,
# 409 lock timeout, 429 rate limit and 5xx. 529 is Anthropic "overloaded" (a 5xx).
_RETRYABLE_STATUS = frozenset({408, 409, 429, 500, 502, 503, 504, 529})

try:  # anthropic comes in via langchain-anthropic; stay importable without it
    import anthropic

    _TRANSIENT_TYPES: tuple[type[BaseException], ...] = (
        anthropic.APIConnectionError,  # includes APITimeoutError
        TimeoutError,
        ConnectionError,
    )
except ImportError:  # pragma: no cover
    _TRANSIENT_TYPES = (TimeoutError, ConnectionError)


class LLMRetryExhaustedError(Exception):
    """Raised when every attempt failed with a retryable error."""

    def __init__(self, attempts: int, last_exception: BaseException):
        super().__init__(f"LLM call failed after {attempts} attempts: {last_exception!r}")
        self.attempts = attempts
        self.last_exception = last_exception


@dataclass(frozen=True)
class RetryPolicy:
    max_attempts: int = 3      # total tries, including the first
    base_delay: float = 1.0    # seconds
    max_delay: float = 10.0    # cap on any single wait

    @classmethod
    def from_env(cls) -> "RetryPolicy":
        return cls(
            max_attempts=int(os.getenv("LLM_RETRY_MAX_ATTEMPTS", "3")),
            base_delay=float(os.getenv("LLM_RETRY_BASE_DELAY", "1.0")),
            max_delay=float(os.getenv("LLM_RETRY_MAX_DELAY", "10.0")),
        )


def _status_code(exc: BaseException) -> int | None:
    code = getattr(exc, "status_code", None)
    if code is None:
        code = getattr(getattr(exc, "response", None), "status_code", None)
    return code


def is_retryable(exc: BaseException) -> bool:
    if isinstance(exc, _TRANSIENT_TYPES):
        return True
    code = _status_code(exc)
    return code in _RETRYABLE_STATUS if code is not None else False


def _retry_after(exc: BaseException) -> float | None:
    headers = getattr(getattr(exc, "response", None), "headers", None)
    if not headers:
        return None
    try:
        # httpx.Headers is case-insensitive, so "retry-after" matches any casing.
        # A plain dict would be case-sensitive; don't "fix" this to another casing.
        return max(0.0, float(headers.get("retry-after")))
    except (TypeError, ValueError):
        return None


def compute_delay(
    policy: RetryPolicy,
    attempt: int,  # 1-based number of the attempt that just failed
    rng: Callable[[], float] = random.random,
    retry_after: float | None = None,
) -> float:
    ceiling = min(policy.max_delay, policy.base_delay * 2 ** (attempt - 1))
    delay = rng() * ceiling  # full jitter
    if retry_after is not None:  # honor the server hint, but never exceed our cap
        delay = max(delay, min(retry_after, policy.max_delay))
    return delay


async def retry_async(
    fn: Callable[[], Awaitable[T]],
    *,
    policy: RetryPolicy | None = None,
    sleep: Callable[[float], Awaitable[None]] = asyncio.sleep,
    rng: Callable[[], float] = random.random,
) -> T:
    policy = policy or RetryPolicy.from_env()
    for attempt in range(1, policy.max_attempts + 1):
        try:
            return await fn()
        except Exception as exc:  # CancelledError is BaseException, so it passes through
            if not is_retryable(exc):
                raise
            if attempt >= policy.max_attempts:
                log.error("LLM call gave up after %d attempts: %r", attempt, exc)
                raise LLMRetryExhaustedError(attempt, exc) from exc
            delay = compute_delay(policy, attempt, rng, _retry_after(exc))
            log.warning("LLM call failed (%r); retry %d/%d in %.2fs",
                        exc, attempt, policy.max_attempts - 1, delay)
            await sleep(delay)
    raise AssertionError("unreachable")  # pragma: no cover
