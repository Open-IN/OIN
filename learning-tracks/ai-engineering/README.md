# AI Engineering Learning Track

**Codebase area**: `sidecar/` (Deep Agents app generation service)

**Stack**: Python 3.11 · FastAPI · LangGraph · Qdrant · docker-py · pytest

**Key concepts**: Model-agnostic LLM integration · RAG pipeline · BYOK (Bring Your Own Keys) · tool loops · workspace jailing

---

## Prerequisites

- Python fundamentals (functions, async/await, dataclasses)
- Basic understanding of how LLMs work (prompt in, completion out)
- No prior LangGraph or RAG experience required at beginner level

Resources to fill gaps: [resources/ai-engineering/README.md](../../resources/ai-engineering/README.md)

---

## Architecture Overview

The sidecar is a FastAPI service that runs a LangGraph agent loop for app generation. The platform's AI layer is intentionally model-agnostic:

```
User prompt
    ↓
FastAPI endpoint (main.py)
    ↓
LangGraph agent (agent.py)  ←── model swappable via DEEP_AGENTS_MODEL env var
    ↓
Tool loop: docker_build → docker_run → docker_stop
           check_user_quota → record_build
    ↓
Running container on Docker Swarm
```

For educational task generation (backend side), the `IAiClient` interface in `src/backend/Infrastructure/AI/` abstracts any provider. Implementations for Gemini, OpenAI, Anthropic, and OpenAI-compatible endpoints all live there.

**BYOK**: When a user supplies their own API key, the key is decrypted at request time and passed to `IAiClient`. The sidecar receives a resolved key — it never calls the decryption layer.

---

## Beginner

**Complete beginner with no Python or AI background?** Follow the step-by-step [Beginner Onboarding Guide](beginner-onboarding.md) first. It runs 8 stages (~8 weeks part-time) from Python fundamentals through building a toy version of the sidecar. Return here once you've graduated.

**Goal**: Understand the agent loop and tool structure. Make a scoped change to an existing tool.

**Typical issues**:
- Add a missing error case to `docker_tools.py` (e.g. handle container already running)
- Add logging to the quota check tool to surface why a build was rejected
- Write a pytest test for an existing tool function
- Fix a prompt formatting issue in `agent.py`

**Files to explore first**:
- `sidecar/main.py` — FastAPI entry point, how `/generate` starts or resumes an agent run
- `sidecar/agent.py` — LangGraph graph definition, model instantiation, tool registration
- `sidecar/tools/docker_tools.py` — docker build/run/stop tool implementations
- `sidecar/tools/quota_tools.py` — per-user quota enforcement

**Checklist before your first PR**:
- [ ] `pytest` passes in `sidecar/`
- [ ] New code has type annotations on all function signatures
- [ ] Workspace writes stay within `WORKSPACE_ROOT/<app_name>/` — never write outside the jail
- [ ] No API keys or tokens hardcoded

---

## Intermediate

**Goal**: Extend the agent with a new tool or modify the LangGraph graph structure.

**Typical issues**:
- Add a new tool: `read_file`, `list_directory`, or `run_tests_in_container`
- Implement the `interrupt_on` branching logic more granularly for `project` vs `sandbox` app types
- Add async Postgres checkpointing so multiple sidecar instances can resume in-flight builds
- Implement a token budget guardrail that halts the agent if it exceeds a per-build token limit
- Add streaming status updates from the agent to the frontend via Server-Sent Events

**Concepts to understand**:
- LangGraph's `interrupt_on` — pausing the graph for human-in-the-loop confirmation
- The Postgres checkpointer (`AsyncPostgresSaver`) — how agent state is saved and resumed across restarts
- `app_type` branching: sandbox builds interrupt more often; project builds trust the user more
- Tool execution isolation: tools must be idempotent or explicitly handle partial state

**Checklist**:
- [ ] New tool is registered in `agent.py` and has a pytest test with a mocked Docker client
- [ ] Prompt changes are tested against at least 3 representative input types
- [ ] Agent state is not stored in-memory — it goes through the Postgres checkpointer
- [ ] Token usage is logged with the audit trail (actor: `deep_agents`)

---

## Advanced

**Goal**: Design the BYOK infrastructure, optimise the RAG pipeline, integrate new AI providers.

**Typical issues**:
- Implement a new `IAiClient` provider for an OpenAI-compatible endpoint (e.g. Groq, Together AI)
- Build the RAG embedding pipeline: chunk student materials → embed → upsert into Qdrant
- Design and implement the BYOK key resolution path: `user_ai_key` (encrypted in DB) → decrypt → inject into agent
- Add evals: run a set of benchmark prompts against the agent and assert output quality metrics
- Implement model fallback: if a BYOK key fails (quota exceeded, invalid), fall back to platform key

**RAG pipeline context**:
```
Student uploads material (PDF, code snippet)
    ↓
Backend chunks the content
    ↓
IAiClient.EmbedAsync() → vector via configured provider
    ↓
Qdrant upsert (collection: student_materials_{student_id})
    ↓
At task generation time: query Qdrant → top-k chunks → inject into prompt
```

**BYOK security rules**:
- Keys are stored encrypted in PostgreSQL (AES-256, key = `AI_ENCRYPTION_KEY`)
- Keys are decrypted in memory only at request time — never cached, never logged
- Decrypted keys are passed via dependency injection, never via environment variables at runtime

**Expectations at this level**:
- You understand and can explain the model-agnostic abstraction end-to-end
- You review AI Engineering PRs and flag prompt injection risks
- You write integration tests that run the agent against a real (but sandboxed) Docker environment

---

## Label

All AI engineering issues are labelled `ai-engineering`. Filter: [`is:open label:ai-engineering`](https://github.com/Open-IN/OIN/issues?q=is%3Aopen+label%3Aai-engineering)
