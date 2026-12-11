import pytest

from llm_retry import (
    LLMRetryExhaustedError,
    RetryPolicy,
    compute_delay,
    is_retryable,
    retry_async,
)


class FakeAPIError(Exception):
    def __init__(self, status_code, retry_after=None):
        super().__init__(f"HTTP {status_code}")
        self.status_code = status_code
        headers = {"retry-after": str(retry_after)} if retry_after is not None else {}
        self.response = type("R", (), {"status_code": status_code, "headers": headers})()


def make_flaky(failures, exc_factory, result="ok"):
    calls = {"n": 0}

    async def fn():
        calls["n"] += 1
        if calls["n"] <= failures:
            raise exc_factory()
        return result

    return fn, calls


class SleepRecorder:
    def __init__(self):
        self.delays = []

    async def __call__(self, d):
        self.delays.append(d)


POLICY = RetryPolicy(max_attempts=4, base_delay=1.0, max_delay=10.0)


@pytest.mark.asyncio
async def test_success_first_try_does_not_sleep():
    fn, calls = make_flaky(0, lambda: FakeAPIError(429))
    sleep = SleepRecorder()
    assert await retry_async(fn, policy=POLICY, sleep=sleep) == "ok"
    assert calls["n"] == 1 and sleep.delays == []


@pytest.mark.asyncio
async def test_retries_on_429_then_succeeds():
    fn, calls = make_flaky(2, lambda: FakeAPIError(429))
    sleep = SleepRecorder()
    assert await retry_async(fn, policy=POLICY, sleep=sleep, rng=lambda: 1.0) == "ok"
    assert calls["n"] == 3
    assert sleep.delays == [1.0, 2.0]  # exponential: base * 2^(n-1)


@pytest.mark.asyncio
async def test_gives_up_after_max_attempts():
    fn, calls = make_flaky(99, lambda: FakeAPIError(429))
    sleep = SleepRecorder()
    with pytest.raises(LLMRetryExhaustedError) as ei:
        await retry_async(fn, policy=POLICY, sleep=sleep)
    assert calls["n"] == POLICY.max_attempts
    assert len(sleep.delays) == POLICY.max_attempts - 1  # no sleep after the final failure
    assert ei.value.attempts == POLICY.max_attempts
    assert ei.value.last_exception.status_code == 429


@pytest.mark.asyncio
async def test_non_retryable_error_raises_immediately():
    fn, calls = make_flaky(99, lambda: FakeAPIError(400))
    sleep = SleepRecorder()
    with pytest.raises(FakeAPIError):
        await retry_async(fn, policy=POLICY, sleep=sleep)
    assert calls["n"] == 1 and sleep.delays == []


@pytest.mark.asyncio
async def test_honors_retry_after_header():
    fn, _ = make_flaky(1, lambda: FakeAPIError(429, retry_after=7))
    sleep = SleepRecorder()
    await retry_async(fn, policy=POLICY, sleep=sleep, rng=lambda: 0.0)
    assert sleep.delays == [7.0]


@pytest.mark.asyncio
async def test_retry_after_is_capped_by_max_delay():
    fn, _ = make_flaky(1, lambda: FakeAPIError(429, retry_after=999))
    sleep = SleepRecorder()
    await retry_async(fn, policy=POLICY, sleep=sleep, rng=lambda: 0.0)
    assert sleep.delays == [POLICY.max_delay]


def test_backoff_grows_and_is_capped():
    delays = [compute_delay(POLICY, a, rng=lambda: 1.0) for a in range(1, 7)]
    assert delays == [1.0, 2.0, 4.0, 8.0, 10.0, 10.0]


def test_jitter_stays_within_bounds():
    assert compute_delay(POLICY, 3, rng=lambda: 0.0) == 0.0
    assert compute_delay(POLICY, 3, rng=lambda: 0.5) == 2.0


@pytest.mark.parametrize("code,expected", [
    (429, True), (500, True), (503, True), (529, True),
    (400, False), (401, False), (404, False),
])
def test_is_retryable_by_status(code, expected):
    assert is_retryable(FakeAPIError(code)) is expected


def test_connection_errors_are_retryable():
    assert is_retryable(ConnectionError()) and is_retryable(TimeoutError())
    