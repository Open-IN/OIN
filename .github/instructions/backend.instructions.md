---
applyTo: "src/backend/**,src/mcp/**"
---

# OIN Backend Instructions

## Stack
.NET 10 · C# 12 · ASP.NET Core · EF Core 10 · Keycloak 24 (OIDC) · PostgreSQL 16

## Clean Architecture layers (src/backend/)
```
Api/            HTTP only — controllers, middleware, DI registration
Application/    CQRS handlers, interfaces, business orchestration
                → MUST NOT reference Infrastructure (enforced at build)
Domain/         Entities, value objects, domain events — pure C#
Infrastructure/ EF Core, HttpClients implementing Application interfaces
```

## CQRS
- Commands: `Application/{Domain}/Commands/*Command.cs` (record) + `*CommandHandler.cs`
- Queries: `Application/{Domain}/Queries/*Query.cs` (record) + optional `*Dto.cs`
- Handlers always return a typed result — never `void`

## Key abstractions (always use these — never bypass)
- `IMcpClient` → GitHub operations (issues, PRs, comments) — implemented in `McpClient.cs`
- `IDeepAgentsClient` → app generation/scaling — implemented in `DeepAgentsClient.cs`
- `IGeminiClient` → AI task generation and PR review
- `IVectorStoreService` → Qdrant RAG queries

## Authentication
- JWT validation via Keycloak JWKS endpoint (configured in `Program.cs`)
- `[Authorize(Roles = "maintainer")]` on admin endpoints
- Never implement custom token issuance or validation

## EF Core / database
- Parameterised queries only — EF Core handles this; no raw SQL string building
- Migrations in `Infrastructure/Persistence/Migrations/`
- `AppDbContext` is the only DbContext for main DB; Keycloak has its own separate DB

## What not to do
- No `NotImplementedException` in production service implementations
- No Octokit calls directly in `src/backend/` — route through `IMcpClient`
- No docker-py / Swarm API calls from .NET — route through `IDeepAgentsClient`
- No secrets in code — environment variables only, never committed
