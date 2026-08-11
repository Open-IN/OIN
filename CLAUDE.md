# OIN — Claude Code Project Context

This file is loaded automatically at the start of every Claude Code session.
Full documentation: `TECHNICAL.md` · `COMMUNITY.md` · `docs/`

## What this repo is
Open Intelligence Network (OIN) — a dual-purpose platform:
- **Edtech app** (`app.oin.ng`) — AI-driven coding tasks, personality assessment, progress tracking, app generation
- **Builder platform** (`oin.ng`) — community for Nigerian/African tech talent; free, 100%

## Monorepo layout
```
src/backend/   .NET 10 Web API — Clean Architecture + CQRS
src/mcp/       .NET 10 MCP Server — GitHub operations via Octokit.NET
src/frontend/  Next.js 14 — authenticated app (app.oin.ng)
src/web/       Next.js 14 — public marketing site (oin.ng)
sidecar/       Python 3.11 FastAPI — Deep Agents app generation (LangGraph)
traefik/       Traefik v3 reverse proxy + Let's Encrypt config
keycloak/      Realm JSON for Keycloak 24 OIDC
swarm/         Reference Swarm stack for generated-app services
docs/          OIN_Brand_Guide.md, OIN_SEO_Guide.md
```

## Hard service boundaries — never cross these
- GitHub operations → `IMcpClient` → `src/mcp/`. No direct Octokit from `src/backend/`.
- Docker/Swarm operations → `IDeepAgentsClient` → `sidecar/`. No docker-py from .NET.
- AI models (Gemini, Deep Agents) never receive secrets, DB connection strings, or API keys.
- Only Traefik mounts Docker socket (read-only, manager node only).

## .NET Clean Architecture (src/backend/)
```
Api/            HTTP only — controllers, middleware, DI registration
Application/    CQRS handlers, interfaces, business orchestration
                MUST NOT reference Infrastructure (build-time enforced)
Domain/         Entities, value objects, domain events — pure C#, zero deps
Infrastructure/ EF Core, HTTP clients, repository implementations
```

## CQRS pattern
```
Application/{Domain}/Commands/  *Command.cs (record) + *CommandHandler.cs
Application/{Domain}/Queries/   *Query.cs (record) + *Dto.cs
```
Handlers always return typed results. Never `void`.

## SOLID (enforced on every PR)
- **SRP** — Controllers: HTTP only. Services: business logic. Repos: data access.
- **OCP** — New behaviour via new implementations. Never modify existing service classes.
- **LSP** — All interface implementations honour the full contract.
- **ISP** — Interfaces have ≤5 methods. `IGeminiClient`, `IMcpClient`, `IDeepAgentsClient` are always separate.
- **DIP** — Constructor injection everywhere.

## Authentication
- Keycloak 24 OIDC — never write custom JWT issuance or session management
- .NET validates tokens via JWKS endpoint — no shared secret
- `next-auth` + Keycloak provider + Authorization Code + PKCE in frontend
- Tokens in encrypted server-side cookie — never `localStorage`

## Security non-negotiables
- Secrets in env vars only — never committed to git
- EF Core parameterised queries only — no raw SQL string concatenation
- No secrets passed to Gemini or Deep Agents

## Frontend — brand summary (src/web/ and src/frontend/)
- Font: Plus Jakarta Sans 400/500/700/800 via `next/font/google`
- Background `#0B1A10`, cards `#1A2E1E`, green `#22C55E`, yellow `#FACC15`
- Borders: `rgba(34,197,94,0.18)` — **no box shadows**
- Body copy max-width 560px. Lucide icons only. Always `next/image`.

## SEO (src/web/ — oin.ng only)
- Every page exports `metadata` with `title`, `description`, `alternates.canonical`
- One `<h1>` per page. Semantic HTML throughout.
- Structured data: `FAQPage` on `/` and `/tracks`; `Event` on `/events`; `Course` on `/platform`

## Testing requirements
- 80% code coverage minimum on all changed code
- Integration tests: Testcontainers with real Postgres — never mocked DB
- Frontend: Jest + React Testing Library
- Python: pytest + pytest-asyncio

## PR conventions
- Max 400 lines per PR — split larger changes
- Commit format: `feat|fix|docs|refactor|test|chore: description #issue-number`

## What is strictly forbidden
| Forbidden | Correct approach |
|---|---|
| Direct Octokit calls from `src/backend/` | `IMcpClient` → MCP server |
| Docker/Swarm calls from .NET | `IDeepAgentsClient` → sidecar |
| Mount Docker socket except Traefik | — |
| `<img>` in Next.js | `next/image` |
| Box shadows in UI | `rgba(34,197,94,0.18)` border |
| `NotImplementedException` in production service impl | Real implementation |
| Secrets in code or git history | Env vars only |

## Useful slash commands
- `/architecture` — full monorepo layout and service boundary detail
- `/coding-standards` — SOLID, testing, auth, security, PR rules
- `/brand` — full OIN brand system (colours, typography, design rules)
- `/seo` — full OIN SEO guide (metadata, structured data, focus keywords)
