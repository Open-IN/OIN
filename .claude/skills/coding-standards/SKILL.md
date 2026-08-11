---
name: coding-standards
description: OIN coding standards — language versions, SOLID rules, testing requirements, auth approach, security rules, PR conventions, and what is strictly forbidden. Reference before writing or reviewing any code.
---

# OIN — Coding Standards

## Language versions
- .NET 10 / C# 12 → `src/backend/`, `src/mcp/`
- TypeScript 5 / Next.js 14 App Router → `src/frontend/`, `src/web/`
- Python 3.11 / FastAPI + LangGraph → `sidecar/`

## SOLID (enforced on every PR)
- **SRP** — Controllers: HTTP only. Services: business logic only. Repos: data access only.
- **OCP** — New behaviour via new implementations. Never modify existing service classes.
- **LSP** — All interface implementations honour the full contract.
- **ISP** — No interface with more than 5 methods. `IGeminiClient`, `IMcpClient`, `IDeepAgentsClient` are always separate.
- **DIP** — Constructor injection everywhere. `Application.csproj` must not reference `Infrastructure.csproj`.

## Testing requirements
- 80% code coverage minimum on all changed code
- Integration tests use Testcontainers — real Postgres, never mocked
- Frontend: Jest + React Testing Library
- Python: pytest + pytest-asyncio

## Authentication
- Keycloak 24 handles all auth — never write custom JWT issuance or session management
- .NET validates JWTs via Keycloak JWKS endpoint — no shared secrets
- `next-auth` with Keycloak OIDC provider in frontend — Authorization Code + PKCE
- Tokens in encrypted server-side session cookie — never `localStorage`

## Security
- Secrets in environment variables only — never committed to git
- EF Core parameterised queries only — no raw SQL string concatenation
- No secrets passed to Gemini or Deep Agents

## PR conventions
- Max 400 lines per PR — split larger changes
- One PR per issue
- Commit format: `feat|fix|docs|refactor|test|chore: description #issue-number`

## Comments
Write no comments unless the WHY is non-obvious: a hidden constraint, a workaround for a specific bug, a subtle invariant. Never describe what the code does.

## What is strictly forbidden
| Forbidden | Use instead |
|---|---|
| Direct Octokit calls from `src/backend/` | `IMcpClient` → MCP server |
| Docker/Swarm calls from .NET | `IDeepAgentsClient` → sidecar |
| Mount Docker socket anywhere except Traefik | — |
| `<img>` in Next.js | `next/image` |
| Box shadows in UI | `rgba(34,197,94,0.18)` border |
| `NotImplementedException` in production service implementations | Real implementation |
