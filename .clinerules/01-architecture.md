# OIN — Architecture

## Monorepo layout
- `src/backend/` — .NET 10 Web API, Clean Architecture + CQRS
- `src/mcp/` — .NET 10 MCP Server (GitHub operations only)
- `src/frontend/` — Next.js 14, authenticated edtech app (`app.oin.ng`)
- `src/web/` — Next.js 14, OIN public marketing site (`oin.ng`)
- `sidecar/` — Python 3.11 FastAPI, Deep Agents app generation (LangGraph + docker-py)
- `traefik/` — Traefik v3 static config
- `keycloak/` — Realm JSON for import at boot
- `swarm/` — Reference stack definition for generated-app services
- `docs/` — Brand guide, SEO guide

## Service boundaries (never cross these)
- GitHub operations (issues, PRs, comments) → `IMcpClient` → `src/mcp/`. No direct Octokit from backend.
- Docker/Swarm operations → `IDeepAgentsClient` → `sidecar/`. No docker-py from .NET.
- AI models never receive secrets, API keys, or connection strings.
- Only Traefik mounts Docker socket (read-only, manager node only).

## .NET Clean Architecture
```
Api/            Controllers + middleware. HTTP handling only.
Application/    Interfaces + CQRS command/query handlers. Zero Infrastructure references.
Domain/         Entities, value objects, domain events. Pure C#.
Infrastructure/ EF Core DbContext, repositories, HTTP client implementations.
```

## CQRS pattern
```
Application/{Domain}/Commands/  *Command.cs (record) + *CommandHandler.cs
Application/{Domain}/Queries/   *Query.cs (record) + *Dto.cs
```
Handlers always return a typed result. Never void.

## app_type flag
`apps.app_type` is `'sandbox'` (edtech) or `'project'` (builder). Controls TTL policy, quota limits, and `interrupt_on` strictness only — not infrastructure. One Swarm, one Postgres, one sidecar for both.

## Domains
- `oin.ng` — public site (`src/web/`)
- `app.oin.ng` — authenticated platform (`src/frontend/`)
- `auth.oin.ng` — Keycloak OIDC
- `*.oin.ng` — generated app subdomains (Deep Agents + Traefik auto-discovery)
