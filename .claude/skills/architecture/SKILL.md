---
name: architecture
description: OIN monorepo architecture, service boundaries, Clean Architecture layers, CQRS pattern, and deployment topology. Reference when making structural decisions or working across services.
---

# OIN — Architecture

Full docs: `TECHNICAL.md`

## Monorepo layout
```
src/backend/   .NET 10 Web API — Clean Architecture + CQRS
src/mcp/       .NET 10 MCP Server — GitHub operations only (Octokit.NET)
src/frontend/  Next.js 14 — authenticated edtech app → app.oin.ng
src/web/       Next.js 14 — OIN public marketing site → oin.ng
sidecar/       Python 3.11 FastAPI — Deep Agents app generation (LangGraph)
traefik/       Traefik v3 static config
keycloak/      Realm JSON imported at Keycloak boot
swarm/         Reference Swarm stack for generated-app service shape
docs/          Brand guide, SEO guide
```

## Hard service boundaries
- GitHub API (issues, PRs, comments) → `IMcpClient` → `src/mcp/`. Never Octokit from `src/backend/`.
- Docker/Swarm ops → `IDeepAgentsClient` → `sidecar/`. Never docker-py from .NET.
- AI models (Gemini, Deep Agents) never receive secrets, tokens, or connection strings.
- Only Traefik mounts Docker socket (read-only, manager node). Sidecar uses Swarm TCP/TLS.

## .NET Clean Architecture layers
```
Api/            HTTP only — controllers, middleware, DI registration
Application/    CQRS handlers + interfaces + business orchestration
                MUST NOT reference Infrastructure (enforced at build time)
Domain/         Entities, value objects, domain events — pure C#, zero deps
Infrastructure/ EF Core, HTTP client implementations of Application interfaces
```

## CQRS (Application layer)
```
Application/{Domain}/Commands/  *Command.cs (record) + *CommandHandler.cs
Application/{Domain}/Queries/   *Query.cs (record) + *Dto.cs
```
Handlers always return a typed result. Never `void`.

## app_type flag
`apps.app_type` = `'sandbox'` (edtech) | `'project'` (builder).
Controls TTL, quota limits, and `interrupt_on` strictness only — not infrastructure.
One Swarm, one Postgres, one sidecar for both types.

## Deployment domains
- `oin.ng` — public marketing site (`src/web/`)
- `app.oin.ng` — authenticated edtech/builder app (`src/frontend/`)
- `auth.oin.ng` — Keycloak OIDC
- `*.oin.ng` — generated app subdomains (Deep Agents + Traefik auto-discovery via Docker labels)

## Deployment topology
Single VPS today: Swarm manager + build-worker on one node. Traefik on manager.
Scale-out: `docker swarm join` on a new box + node label. Zero code or config changes.
