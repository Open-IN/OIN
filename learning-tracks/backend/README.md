# Backend Learning Track

**Codebase areas**: `src/backend/` (core API), `src/mcp/` (GitHub operations via MCP)

**Stack**: ASP.NET Core 10 · C# 14 · EF Core 10 · Clean Architecture · Keycloak JWT · xUnit · Testcontainers

---

## Prerequisites

- Basic knowledge of C# or another strongly-typed OOP language
- Familiarity with REST APIs (HTTP verbs, status codes, request/response)
- No prior .NET experience required at beginner level

Resources to fill gaps: [resources/backend/README.md](../../resources/backend/README.md)

---

## Architecture Overview

The backend follows Clean Architecture with strict layer isolation. Before writing any code, read [TECHNICAL.md — Service Breakdown §2](../../TECHNICAL.md) and understand these four layers:

```
Api           → HTTP handling only (controllers, middleware)
Application   → Business logic (services, interfaces) — zero infrastructure references
Domain        → Entities, value objects, domain events — no dependencies
Infrastructure → EF Core, external HTTP clients (AI, MCP, sidecar, Qdrant)
```

The build enforces this: `Application.csproj` cannot reference `Infrastructure.csproj`. If your change violates this, CI will fail.

---

## Beginner

**Goal**: Read an existing flow end-to-end. Make a small, well-tested change inside one layer.

**Typical issues**:
- Add a missing validation rule to an existing command handler
- Add a new field to an API response DTO
- Fix a bug in an existing repository method
- Write a missing unit test for an existing service

**Files to explore first**:
- `src/backend/Api/Controllers/StudentsController.cs` — entry point for student endpoints
- `src/backend/Application/Students/` — service layer for student logic
- `src/backend/Domain/Entities/Student.cs` — the core domain entity
- `src/backend/Infrastructure/Persistence/` — EF Core DbContext and repositories

**Checklist before your first PR**:
- [ ] Change lives in the correct layer (no business logic in controllers; no infrastructure in Application)
- [ ] New or modified method has a unit test
- [ ] `dotnet test` passes in `src/backend`
- [ ] No `NotImplementedException` in any interface implementation

---

## Intermediate

**Goal**: Implement a feature that crosses two or more layers. Write integration tests.

**Typical issues**:
- Implement a new student endpoint (controller → service → repository → DB)
- Add a new domain event and its handler
- Extend the BYOK flow: resolve and decrypt a user's AI key before task generation
- Add rate limiting per-user to the task generation endpoint
- Implement the `GET /api/students/{id}/progress` aggregation query

**Concepts to understand**:
- How the JWT from Keycloak is validated in `Api/Middleware/` and injected as claims
- How `IAiClient` abstracts the AI provider — never call a provider SDK directly from Application
- How `IMcpClient` wraps all GitHub operations — never call Octokit directly from the backend

**Integration test pattern** (Testcontainers spins up a real Postgres):
```csharp
public class StudentProgressTests : IClassFixture<IntegrationTestFixture>
{
    // Fixture starts Postgres container, runs migrations, seeds data
    // Tests call the API layer directly — no mocks for the DB
}
```

**Checklist**:
- [ ] Integration test covers the happy path with a real database (Testcontainers)
- [ ] Error paths return the correct HTTP status code and problem details
- [ ] New domain entity or event has a unit test for its business rules
- [ ] EF Core migration is included if the schema changed

---

## Advanced

**Goal**: Design cross-service features, implement security-sensitive flows, review others' PRs.

**Typical issues**:
- Design and implement the BYOK key storage (encrypted at rest with `AI_ENCRYPTION_KEY`)
- Implement the audit log query API (`GET /api/audit-logs`)
- Add OpenTelemetry tracing across the API → sidecar → MCP call chain
- Optimise a slow EF Core query using raw SQL or a compiled query
- Implement webhook signature verification for GitHub events (`src/backend/Api/Controllers/WebhooksController.cs`)

**Expectations at this level**:
- You understand the SOLID enforcement rules and actively apply them in review comments
- You can explain the security model (JWT validation, service-to-service tokens, BYOK encryption)
- You catch layer violations in other contributors' PRs before they reach maintainers
- You write migration scripts that are safe under concurrent reads (no lock-table operations)

---

## Label

All backend issues are labelled `be`. Filter: [`is:open label:be`](https://github.com/Open-IN/OIN/issues?q=is%3Aopen+label%3Abe)
