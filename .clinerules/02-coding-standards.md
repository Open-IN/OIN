# OIN — Coding Standards

## Language versions
- .NET 10 / C# 12 — `src/backend/` and `src/mcp/`
- TypeScript 5 / Next.js 14 App Router — `src/frontend/` and `src/web/`
- Python 3.11 — `sidecar/`

## SOLID (strictly enforced on every PR)
- **SRP** — Controllers: HTTP only. Services: business logic only. Repos: data access only.
- **OCP** — New behaviour via new implementations of existing interfaces. Never modify existing service classes.
- **LSP** — All interface implementations honour the full contract. `NotImplementedException` banned in production code.
- **ISP** — No interface with more than 5 methods. `IGeminiClient`, `IMcpClient`, `IDeepAgentsClient` are separate.
- **DIP** — Constructor injection everywhere. `Application.csproj` cannot reference `Infrastructure.csproj`.

## Testing requirements
- 80% code coverage minimum on all changed code
- Integration tests use Testcontainers — real Postgres, never mocked
- Frontend: Jest + React Testing Library
- Python: pytest + pytest-asyncio

## Comments
Write no comments unless the WHY is non-obvious (hidden constraint, workaround for a specific bug, subtle invariant). Never explain WHAT the code does.

## PR rules
- Max 400 lines per PR — split larger changes
- One PR per issue
- Commit format: `feat|fix|docs|refactor|test|chore: description #issue-number`

## Authentication
- Keycloak 24 handles all auth — never write custom JWT issuance or session management
- .NET validates JWTs via Keycloak JWKS endpoint — no shared secret
- `next-auth` with Keycloak OIDC provider in frontend — Authorization Code + PKCE
- Tokens in encrypted server-side session cookie — never `localStorage`

## Security
- Secrets in environment variables only — never committed to git
- EF Core parameterised queries only — no raw SQL string concatenation
- `NotImplementedException` banned in production service implementations
- No secrets passed to Gemini or Deep Agents

## What never to do
- Direct Octokit calls from `src/backend/` — use `IMcpClient`
- Direct docker-py/Swarm calls from .NET — use `IDeepAgentsClient`
- Mount `/var/run/docker.sock` on anything except Traefik (read-only, manager node)
- `<img>` tags in Next.js — always `next/image`
- Box shadows in UI — use `rgba(34,197,94,0.18)` borders
