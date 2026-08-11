# AI Engineering Resources

Setup guides and references for contributors to `sidecar/` and the AI abstraction layer in `src/backend/Infrastructure/AI/`.

---

## Local Setup

### Prerequisites

```bash
python --version   # must be 3.11+
pip --version
```

Install Python 3.11 via [pyenv](https://github.com/pyenv/pyenv) (macOS/Linux) or the official installer (Windows).

### Run the sidecar

```bash
cd sidecar
python -m venv .venv
source .venv/bin/activate   # Windows: .venv\Scripts\activate
pip install -r requirements.txt

cp .env.example .env
# Set DEEP_AGENTS_MODEL, your AI provider key, SWARM_MANAGER_URL, POSTGRES_URL

uvicorn main:app --reload --port 8001
```

The sidecar runs at `http://localhost:8001`. The backend connects to it via `DEEP_AGENTS_SIDECAR_URL`.

### Key commands

| Command | What it does |
|---|---|
| `uvicorn main:app --reload` | Start dev server with hot reload |
| `pytest` | Run all tests |
| `pytest -v -k "test_docker"` | Run matching tests only |
| `pip freeze > requirements.txt` | Update dependencies after adding packages |

---

## Model-Agnostic Architecture

The platform is not tied to any AI provider. Two abstraction points:

**Sidecar (app generation)**:
```python
# agent.py — swap provider via env var
model = os.getenv("DEEP_AGENTS_MODEL", "anthropic:claude-sonnet-4-6")
# Supported: anthropic:*, openai:*, google-genai:*, or any LangChain chat model
```

**Backend (task generation)**:
```
IAiClient (Application layer interface)
  ↓
GeminiAiClient     (Infrastructure/AI/GeminiAiClient.cs)
OpenAiClient       (Infrastructure/AI/OpenAiClient.cs)
AnthropicAiClient  (Infrastructure/AI/AnthropicAiClient.cs)
OpenAiCompatibleClient (Infrastructure/AI/OpenAiCompatibleClient.cs)
```

The active implementation is selected at startup via `AI_PROVIDER` env var.

---

## BYOK (Bring Your Own Keys)

Users can bring their own AI API keys. The platform handles:

1. **Storage**: Keys are encrypted with AES-256 using `AI_ENCRYPTION_KEY` before storing in Postgres
2. **Resolution**: `IStudentContextService` decrypts the key at request time
3. **Injection**: The decrypted key is passed to `IAiClient` — never exposed to the sidecar or GitHub
4. **Fallback**: If the user has no BYOK key, the platform's shared key is used (with quota enforcement)

When implementing BYOK-related features, the key must never appear in:
- Logs
- API responses
- Environment variables at runtime (only the encrypted form is stored)
- Prompt strings sent to the AI model

---

## Core Technology References

### Python Async

- [asyncio docs](https://docs.python.org/3/library/asyncio.html) — the sidecar is fully async
- [FastAPI async routes](https://fastapi.tiangolo.com/async/) — when to use `async def` vs `def`

### FastAPI

- [FastAPI docs](https://fastapi.tiangolo.com/) — route definitions, dependency injection, Pydantic models
- [Background tasks](https://fastapi.tiangolo.com/tutorial/background-tasks/) — used for long-running builds

### LangGraph

- [LangGraph docs](https://langchain-ai.github.io/langgraph/) — graph construction, nodes, edges, state
- [Human-in-the-loop](https://langchain-ai.github.io/langgraph/concepts/human_in_the_loop/) — how `interrupt_on` works
- [Persistence & checkpointing](https://langchain-ai.github.io/langgraph/concepts/persistence/) — Postgres checkpointer

### Qdrant (Vector Store / RAG)

- [Qdrant docs](https://qdrant.tech/documentation/) — collection setup, upsert, search
- [Qdrant Python client](https://github.com/qdrant/qdrant-client) — the client used in the backend
- RAG pipeline context: chunks are upserted per-student; retrieved at task generation time with a cosine similarity search

### AI Providers

| Provider | Model string format | Notes |
|---|---|---|
| Anthropic | `anthropic:claude-sonnet-4-6` | Default for sidecar |
| Google Gemini | `google-genai:gemini-2.5-flash` | Default for task gen |
| OpenAI | `openai:gpt-4o` | Full support |
| OpenAI-compatible | `openai-compatible:model-name` | Set `AI_BASE_URL` |
| Groq | `groq:llama3-8b-8192` | Via OpenAI-compatible |

---

## Testing

- [pytest docs](https://docs.pytest.org/) — test runner
- [unittest.mock](https://docs.python.org/3/library/unittest.mock.html) — mock Docker client in unit tests
- Coverage target: 70% line coverage. Run `pytest --cov=. --cov-report=term`.

---

## Useful Tools

- [LangSmith](https://smith.langchain.com/) — LangGraph trace viewer (set `LANGCHAIN_TRACING_V2=true`)
- [Qdrant Web UI](http://localhost:6333/dashboard) — inspect collections locally when Qdrant is running
- [Ollama](https://ollama.com/) — run models locally without API keys (good for testing without spend)
- [httpie](https://httpie.io/) — ergonomic HTTP client for testing FastAPI endpoints from the terminal
