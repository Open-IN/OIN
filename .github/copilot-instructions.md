# Open Intelligence Network — Copilot Instructions

This is the OIN monorepo. It contains a dual-purpose edtech + app-generation platform plus the OIN public marketing site. Read these instructions before suggesting any code.

## Monorepo layout
```
src/backend/   .NET 10 Web API — Clean Architecture + CQRS
src/mcp/       .NET 10 MCP Server — GitHub operations (Octokit.NET)
src/frontend/  Next.js 14 — authenticated edtech app → app.oin.ng
src/web/       Next.js 14 — OIN public marketing site → oin.ng
sidecar/       Python 3.11 FastAPI — Deep Agents app generation (LangGraph)
```

## Hard rules — always follow these

### Service boundaries
- GitHub API (issues, PRs, comments) must go through `IMcpClient` → `src/mcp/`. Never call Octokit from `src/backend/`.
- Docker/Swarm operations must go through `IDeepAgentsClient` → `sidecar/`. Never call docker-py from .NET.
- Neither Gemini nor Deep Agents ever receive secrets, tokens, or connection strings.

### .NET backend layers
- `Api/` — controllers handle HTTP only. No business logic.
- `Application/` — CQRS handlers and interfaces. Zero references to `Infrastructure/`.
- `Domain/` — entities and events. Pure C#, no external dependencies.
- `Infrastructure/` — EF Core, HTTP clients. Implements Application interfaces only.

### CQRS (Application layer)
Each domain has `Commands/` and `Queries/` subdirectories. Every command/query is a `record`. Handlers return a typed result — never `void`.

### Authentication
Keycloak 24 handles everything. Never write custom JWT issuance or session management. .NET validates via JWKS endpoint. Frontend uses `next-auth` with Keycloak OIDC provider. Tokens in encrypted server-side cookies — never `localStorage`.

### SOLID
- SRP: one responsibility per class — controllers/services/repos/MCP/sidecar each own their own concern
- DIP: inject all dependencies via constructor; `Application.csproj` cannot reference `Infrastructure.csproj`
- LSP: never use `NotImplementedException` in production service code
- ISP: no interface with more than 5 methods; `IGeminiClient`, `IMcpClient`, `IDeepAgentsClient` are separate

### Language versions
.NET 10 · C# 12 · TypeScript 5 · Next.js 14 · Python 3.11

### Testing
80% coverage minimum on changed code. Integration tests hit real Postgres via Testcontainers — no mocked DB.

### Security
- Secrets in environment variables only — never in code or committed config files
- Only Traefik mounts Docker socket (read-only on manager node)
- Parameterised queries via EF Core — no raw SQL string concatenation

## What to avoid suggesting
- Direct Octokit calls from `src/backend/`
- Direct Docker API calls from .NET
- Custom auth/JWT code
- `NotImplementedException` in service implementations
- Box shadows in UI components (use low-opacity green borders)
- `<img>` tags in Next.js (use `next/image`)
- Secrets in any file that is committed to git
