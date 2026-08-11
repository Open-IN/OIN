# OIN — Conventions (Aider)

Load with `/read CONVENTIONS.md` for caching. Keep this file as the source of truth for all AI coding conventions in this monorepo.

## Stack
- `.NET 10 / C# 12` — `src/backend/` (Web API), `src/mcp/` (MCP Server)
- `TypeScript 5 / Next.js 14` — `src/frontend/` (edtech app), `src/web/` (marketing site)
- `Python 3.11 / FastAPI` — `sidecar/` (Deep Agents, LangGraph)

## Service boundaries
- GitHub API → always through `IMcpClient` → MCP server. Never Octokit from backend.
- Docker/Swarm → always through `IDeepAgentsClient` → sidecar. Never docker-py from .NET.
- AI models (Gemini, Deep Agents) never receive secrets or credentials.
- Only Traefik mounts Docker socket (read-only, manager node).

## .NET backend (Clean Architecture + CQRS)
- `Api/` — HTTP only, no business logic
- `Application/` — CQRS handlers + interfaces, zero references to Infrastructure
- `Domain/` — entities and events, pure C#
- `Infrastructure/` — EF Core, HTTP client implementations
- Commands: `*Command.cs` (record) + `*CommandHandler.cs`. Queries: `*Query.cs` (record) + `*Dto.cs`. Never void returns.

## SOLID (all layers)
- One responsibility per class (controllers/services/repos are separate concerns)
- Constructor injection everywhere
- No `NotImplementedException` in production service implementations
- Application layer cannot reference Infrastructure (build-time enforced)

## Auth
- Keycloak 24 OIDC handles everything — no custom JWT code
- .NET validates via JWKS endpoint
- Frontend uses next-auth with Keycloak provider; tokens in encrypted server-side cookie

## Frontend brand (src/web/ and src/frontend/)
- Font: Plus Jakarta Sans 400/500/700/800 only
- BG `#0B1A10`, cards `#1A2E1E`, green `#22C55E`, yellow `#FACC15`
- No box shadows — use `rgba(34,197,94,0.18)` borders
- Body copy max-width 560px. Lucide icons only. `next/image` always.

## SEO (src/web/ — oin.ng)
- Every page exports `metadata` with `title`, `description`, `alternates.canonical` (`https://oin.ng/...`)
- One `<h1>` per page. Semantic HTML. `next/image` with `alt` on all images.

## Testing
- 80% coverage on changed code. Testcontainers for integration tests (real Postgres).
- No mocked DB in integration tests.

## Security
- Secrets in env vars only — never committed
- EF Core parameterised queries only
