# AI Engineering Track — Beginner Onboarding Guide

**Who this is for**: Complete beginners with little or no prior Python, AI, or backend experience who want to contribute to the OIN Deep Agents sidecar.

**Design principle**: Don't teach generic "AI engineering." Teach the exact slice of it the sidecar actually uses — Python, FastAPI, LangGraph, Docker, and the Git/GitHub workflow OIN runs on. By the end of Stage 8, you should be able to open [TECHNICAL.md](../../TECHNICAL.md), understand the Deep Agents Sidecar section end to end, and comfortably pick up a real starter issue.

**Timelines are estimates, not deadlines.** Move to the next stage when the deliverable is solid — some stages will take 3 days, others 10. The full path is designed to land around 8 weeks for someone working part-time (~2 hours per day).

---

## Before You Start

Complete the three OIN prerequisite modules first. You will need all of them:

| Module | Link | Why it matters here |
|---|---|---|
| Agile & GitHub Projects | [agile-github-projects.md](../prerequisites/agile-github-projects.md) | Your stage deliverables are tracked as GitHub Issues |
| Git & GitHub | [git-github.md](../prerequisites/git-github.md) | Stage 2 builds on this — you need the basics already |
| AI & LLM Basics | [ai-llm-basics.md](../prerequisites/ai-llm-basics.md) | Stage 4 deepens what you learned here |

If you haven't completed them, do those first.

---

## How This Track Works

- **8 stages** across 2 phases. Each stage has a theory component, a hands-on build, and a short deliverable.
- **Async-first**: post status updates on your assigned issue when you're blocked, when you finish a stage, or when your understanding of something changes. You don't need to wait for a call.
- **Deliverables as mini-PRs**: each stage deliverable is opened as a PR against the practice repo. This gets you fluent in the OIN PR workflow before it matters on a real issue.
- **Mentor pairing**: you'll be paired with a mentor for async code review. Light touch — they're not lecturing, they're reviewing.

---

## Phase 1 — Foundations

### Stage 1 — Python Fundamentals

**Estimated timeline**: 4–7 days

**Goal**: Comfortable writing and running basic Python.

**What to learn**:
- Syntax, variables, control flow (`if`/`for`/`while`), functions
- Core data structures: lists, dicts, sets, tuples — and when to use each
- Basic OOP: classes, `__init__`, instance methods
- Virtual environments (`venv`) and `pip install`

```bash
# Set up a virtual environment — you'll do this for every Python project
python -m venv .venv
source .venv/bin/activate   # Windows: .venv\Scripts\activate
pip install <package>
```

**Deliverable**: A small CLI script — for example, a task tracker that can add, list, and mark tasks as done. Must use at least two functions and one class.

**Resources**:
- [CS50P](https://cs50.harvard.edu/python/) (Harvard, free) — structured, beginner-friendly
- [Automate the Boring Stuff with Python](https://automatetheboringstuff.com/) (free online) — practical focus

---

### Stage 2 — Intermediate Python + OIN Git Workflow

**Estimated timeline**: 4–7 days

**Goal**: Write testable code and use Git the way OIN does.

**What to learn**:

*Python*:
- Error handling (`try/except/finally`), custom exceptions
- File I/O, reading and writing JSON
- `pytest` basics — write 3–5 unit tests for Stage 1's script

*Git & GitHub (OIN-specific)*:

If you completed the prerequisites, the Git basics are review. Focus on the **OIN-specific workflow** below:

```bash
# OIN branch naming convention
git checkout -b feat/23-add-word-count-tool
#                 └── type/issue-number-short-description
#
# Types: feat · fix · refactor · docs · test · chore

# Commit messages: imperative mood, describes what the commit does
git commit -m "Add word count tool with pytest tests"

# Push and open a PR
git push origin feat/23-add-word-count-tool
# GitHub will show a prompt to open a PR
```

PR title format: `[type] short description` — e.g. `[feat] Add word count tool`

PRs target `main`. Maintainers squash-merge — you do not need to squash your own commits.

**Deliverable**: Open a real PR against the practice repo with tests, following OIN's branch/commit/PR conventions exactly. A mentor will review it.

**Resources**:
- [Learn Git Branching](https://learngitbranching.js.org/) (interactive, free)
- [OIN CONTRIBUTING.md](../../CONTRIBUTING.md) — the authoritative source for OIN conventions

---

### Stage 3 — APIs & Web Fundamentals

**Estimated timeline**: 5–8 days

**Goal**: Understand HTTP/REST and build a minimal API. This is the shape of the sidecar.

**What to learn**:
- HTTP basics: methods (`GET`, `POST`), status codes (`200`, `201`, `400`, `404`, `422`, `500`), headers, JSON payloads
- REST API design: resources, endpoints, request/response patterns
- FastAPI: routes, path parameters, request bodies (Pydantic models), dependency injection
- Environment variables and `.env` files — how OIN configures every service

**Build a toy version of the sidecar's API shape**:

```python
# Your goal: an API that mirrors the real sidecar's endpoints
# sidecar/main.py has: POST /generate · GET /status/{app_name} · GET /health

from fastapi import FastAPI
from pydantic import BaseModel

app = FastAPI()

class GenerateRequest(BaseModel):
    app_name: str
    prompt: str

@app.get("/health")
async def health():
    return {"status": "ok"}

@app.post("/generate")
async def generate(req: GenerateRequest):
    # stub — you'll make this do something real in Stage 6
    return {"app_name": req.app_name, "status": "queued"}
```

**Deliverable**: A working FastAPI app with `/health`, `/generate` (POST), and `/status/{name}` (GET) endpoints. Tested with `pytest` and FastAPI's `TestClient`. Push as a PR.

**Resources**:
- [FastAPI official tutorial](https://fastapi.tiangolo.com/tutorial/) — excellent, free, matches the stack exactly
- [Pydantic docs](https://docs.pydantic.dev/latest/) — FastAPI uses Pydantic for request/response models

---

### Stage 4 — LLMs & Tool Calling

**Estimated timeline**: 5–8 days

**Goal**: Understand what an LLM actually does before touching an agent framework.

**What to learn**:

You already covered LLM fundamentals in [prerequisites Module 3](../prerequisites/ai-llm-basics.md). This stage goes deeper on what actually matters for building agents:

- **Tool calling / function calling** — the single most important concept in this track
  - The model doesn't execute code. It returns a structured JSON description of a tool it wants to call.
  - Your code reads that JSON, calls the actual function, and sends the result back to the model.
  - This loop is the entire mechanism behind Deep Agents.
- Structured output: how to get models to return predictable JSON instead of prose
- System prompts for agents: how to scope a model's behaviour tightly
- Model-agnosticism as a design principle — why OIN doesn't hardcode a provider

**Hands-on exercise — build a raw tool-calling loop**:

Before using any agent framework, build the loop yourself so Stage 6 isn't magic:

```python
import anthropic  # or any provider's SDK

client = anthropic.Anthropic()

tools = [
    {
        "name": "word_count",
        "description": "Count the words in a text string",
        "input_schema": {
            "type": "object",
            "properties": {"text": {"type": "string"}},
            "required": ["text"]
        }
    }
]

# 1. Send prompt + tool definitions to the model
response = client.messages.create(
    model="claude-sonnet-4-6",
    max_tokens=1024,
    tools=tools,
    messages=[{"role": "user", "content": "How many words are in 'hello world foo bar'?"}]
)

# 2. Model returns a tool_use block instead of text
tool_call = response.content[0]  # {"type": "tool_use", "name": "word_count", "input": {...}}

# 3. Your code executes the tool
def word_count(text: str) -> int:
    return len(text.split())

result = word_count(**tool_call.input)

# 4. Send the result back to the model
# (model then generates a final text response using the tool result)
```

**Deliverable**: A working Python script that: sends a prompt to any LLM API, receives a tool call, executes a simple local tool (not Docker — anything safe like word count or date formatting), and sends the result back to get a final response. Push as a PR with tests that mock the API call.

**Resources**:
- [Anthropic tool use docs](https://docs.anthropic.com/en/docs/build-with-claude/tool-use) — clear explanation of the tool-calling contract
- [OpenAI function calling docs](https://platform.openai.com/docs/guides/function-calling) — same concept, different provider
- Both are worth reading since OIN is model-agnostic and the pattern is identical across providers

> **Why not skip to LangGraph?** Teams that jump straight to the framework without understanding raw tool-calling tend to treat agents as magic. That shows up later as an inability to debug agent behaviour. Build the loop by hand once, then use the framework.

---

### Phase 1 Checkpoint (~3–4 weeks in)

Before moving to Phase 2, you should be able to answer yes to all of these:

- [ ] Can you write a Python class with an `__init__` and two methods, with pytest tests, without looking anything up?
- [ ] Can you open a PR against a repo following OIN's branch/commit/title conventions without being reminded?
- [ ] Can you build a FastAPI endpoint that accepts a JSON body and returns a JSON response?
- [ ] Can you explain — in your own words, without notes — what a tool call is and why the model doesn't execute code itself?

If any answer is no, stay in Phase 1 until it is. It is better to slow down here than to arrive at LangGraph confused about the fundamentals.

---

## Phase 2 — Applied Agent Engineering

### Stage 5 — Agent Patterns & Intro to LangGraph

**Estimated timeline**: 4–6 days

**Goal**: Understand the ReAct-style loop before using the framework that abstracts it.

**What to learn**:
- The agent loop: observe → think → act → observe again
- Why a graph/state-machine model (LangGraph) is better than a `while True` loop for production agents:
  - Explicit state makes debugging possible
  - Checkpointing (saving state to Postgres) makes resumption possible
  - `interrupt_on` gives you human-in-the-loop control without restructuring your code
- LangGraph basics: state, nodes, edges, conditional branching

**Read the real code**:

Open [`sidecar/agent.py`](../../sidecar/agent.py) in the repo and read the `build_agent()` function alongside the [TECHNICAL.md Deep Agents Sidecar section](../../TECHNICAL.md). Walk through `create_deep_agent(...)` line by line:

```python
def build_agent(app_type: str):
    return create_deep_agent(
        model="anthropic:claude-sonnet-4-6",  # ← swappable via env var
        tools=[docker_build_tool, docker_run_tool, docker_stop_tool,
               check_user_quota, record_build],
        interrupt_on=["docker_run_tool"] if app_type == "sandbox" else ["edit_file_tool"],
        checkpointer=AsyncPostgresSaver(...)
    )
```

Ask yourself: What happens at each `interrupt_on` trigger? What does the checkpointer save? What is `app_type` controlling?

**Deliverable**: A short written explainer (300–500 words, your own words) of how `interrupt_on` changes agent behaviour between `sandbox` and `project` app types, and why that distinction matters for learner safety vs. builder freedom. Post it as a comment on your stage issue — not a document, a comment. Forces conciseness.

**Resources**:
- [LangGraph concepts](https://langchain-ai.github.io/langgraph/concepts/) — state, nodes, edges
- [LangGraph human-in-the-loop](https://langchain-ai.github.io/langgraph/concepts/human_in_the_loop/) — how `interrupt_on` works

---

### Stage 6 — Deep Agents Hands-On

**Estimated timeline**: 6–9 days

**Goal**: Build a working toy Deep Agent with a custom tool.

**What to build**:

```python
from deepagents import create_deep_agent

def word_count_tool(text: str) -> dict:
    """Count words in a text string."""
    return {"count": len(text.split()), "text": text}

agent = create_deep_agent(
    model="anthropic:claude-sonnet-4-6",  # try swapping this to "openai:gpt-4o"
    tools=[word_count_tool],
    system_prompt=(
        "You are a text analysis assistant. "
        "When asked to count words, always use the word_count tool."
    )
)

result = agent.invoke({"messages": [{"role": "user", "content": "How many words in 'foo bar baz'?"}]})
```

**Key exercises**:
1. Get the agent working with a safe custom tool (word count, date formatter, anything with no side effects)
2. **Swap the model provider** — change `model="anthropic:claude-sonnet-4-6"` to `model="openai:gpt-4o"` (or any provider you have access to). Observe that the tool-calling behaviour is identical. This is what model-agnostic means in practice.
3. Add `interrupt_on=["word_count_tool"]` and observe how the agent pauses for human confirmation before executing the tool

**Deliverable**: A working local script using Deep Agents with one custom tool, model-swapping demonstrated (a comment in the PR showing the output from two different providers), and pytest tests that mock the model call. Push as a PR.

**Resources**:
- [Deep Agents (LangGraph) docs](https://langchain-ai.github.io/langgraph/how-tos/create-react-agent/) — the underlying pattern
- Real sidecar for reference: [`sidecar/agent.py`](../../sidecar/agent.py), [`sidecar/tools/`](../../sidecar/tools/)

---

### Stage 7 — Docker Fundamentals

**Estimated timeline**: 4–6 days

**Goal**: Understand containers well enough to read (not yet modify) [`sidecar/tools/docker_tools.py`](../../sidecar/tools/docker_tools.py).

**What to learn**:
- Images vs. containers — what the difference is and why it matters
- `Dockerfile` basics: `FROM`, `WORKDIR`, `COPY`, `RUN`, `CMD`
- `docker build` / `docker run` / `docker ps` / `docker logs`
- Why OIN uses Swarm TCP/TLS instead of a mounted Docker socket — read the [Security Model section of TECHNICAL.md](../../TECHNICAL.md) and understand why `/var/run/docker.sock` mounting is a security risk
- `docker-py` basics: creating a client, listing containers (read-only exercises against your local Docker)

**Read the real code**:

Open [`sidecar/tools/docker_tools.py`](../../sidecar/tools/docker_tools.py). For each function, write a one-line comment (for yourself) describing what it does and what could go wrong. You don't need to modify it — just understand it.

**Deliverable**: Containerize the Stage 3 FastAPI toy app with a `Dockerfile`. Run it locally. Hit `/health` from outside the container and confirm it responds. Push the `Dockerfile` as a PR.

```dockerfile
FROM python:3.11-slim
WORKDIR /app
COPY requirements.txt .
RUN pip install --no-cache-dir -r requirements.txt
COPY . .
EXPOSE 8001
CMD ["uvicorn", "main:app", "--host", "0.0.0.0", "--port", "8001"]
```

**Resources**:
- [Docker official getting started](https://docs.docker.com/get-started/) — Stages 1–3 cover everything needed here
- [docker-py docs](https://docker-py.readthedocs.io/en/stable/) — the Python client used in the sidecar

---

### Stage 8 — Capstone Project

**Estimated timeline**: 7–10 days

**Goal**: Stitch everything together into something that mirrors the real sidecar's shape, end to end.

**What to build**:

A minimal FastAPI service that:
1. Exposes `POST /generate` accepting `{ "app_name": str, "prompt": str }`
2. Triggers a Deep Agent with one custom tool
3. The tool does something inside a Docker container (run a script, echo a response, anything)
4. Returns the result to the caller

It does not need to be production-grade. It needs to prove you can navigate the same layers the real sidecar has:

```
POST /generate (FastAPI)
    ↓
Deep Agent (LangGraph)
    ↓
Custom tool
    ↓
Docker container
    ↓
Result returned to caller
```

**Code review standard**: your mentor will review this against the same bar that real OIN PRs are held to:
- Tests exist and cover the happy path and at least one error path
- Functions do one thing (no 50-line functions that mix HTTP handling and agent logic)
- No secrets hardcoded — all config via environment variables
- `docker-py` calls are isolated from the agent logic (mirrors `docker_tools.py` in the real sidecar)

**Deliverable**: Final PR + a 15-minute async walkthrough (written comment or short video) explaining your design decisions: why you structured it the way you did, what you would do differently with more time, and one thing in the real sidecar that you now understand that you didn't before Stage 1.

---

## Graduation Checklist

You're ready for real issues when you can do all of these without prompts or help:

- [ ] Open a PR following OIN's branch/commit/PR conventions unassisted
- [ ] Write pytest tests for new code as a natural part of development, not as an afterthought
- [ ] Explain the agent tool-calling loop in plain English to someone who hasn't heard of LangGraph
- [ ] Open [`sidecar/agent.py`](../../sidecar/agent.py) and [`sidecar/tools/docker_tools.py`](../../sidecar/tools/docker_tools.py) in the real repo and describe what each function does and why
- [ ] Have shipped at least one containerized service, even a toy one

---

## After Graduation: First Real Issues

- Start on [`good first issue`](https://github.com/Open-IN/OIN/issues?q=is%3Aopen+label%3A%22good+first+issue%22+label%3Aai-engineering) issues in the sidecar — small tool additions, missing test coverage, documentation fixes. Not core agent-loop or Swarm-orchestration changes yet.
- Mentor pairing continues for your first 2–3 real issues, then tapers off once 2–3 PRs merge cleanly.
- When you claim an issue: comment to claim it, wait for assignment, then move it to In Progress on the board.

---

## Notes for Mentors Running This Track

**Timezone spread**: keep the weekly sync optional and always post a written summary. The deliverable-based structure means nobody is blocked waiting for a live session.

**Uneven starting points**: some "complete beginners" will clear Stages 1–2 in 3 days. Let them move ahead individually rather than holding a cohort in lockstep. The Phase 1 checkpoint is the real gate, not a calendar date.

**Don't skip Stage 4**: the raw tool-calling exercise exists specifically to prevent "LangGraph as magic" thinking. It will pay off in Stage 7 when volunteers can actually read `docker_tools.py` and understand what it is doing.

**Track actual pace vs. estimate**: if most volunteers consistently run long on a stage, that's a signal the deliverable or resource is miscalibrated — revisit it rather than just extending the timeline.
