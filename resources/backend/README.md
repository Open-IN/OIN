# Backend Resources

Setup guides and references for contributors to `src/backend/` and `src/mcp/`.

---

## Local Setup

### Prerequisites

```bash
# .NET 10 SDK
dotnet --version   # must be 10.x
```

Install from [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/10.0).

You also need Docker running for Testcontainers (integration tests spin up a real Postgres container).

### Run the backend

```bash
cd src/backend
cp Api/.env.example Api/.env   # fill in AI_API_KEY, DB connection string, etc.
dotnet run --project Api        # http://localhost:5000
```

### Run the MCP server

```bash
cd src/mcp
cp .env.example .env   # fill in GitHub App credentials
dotnet run              # http://localhost:5001 (internal only)
```

### Key commands

| Command | What it does |
|---|---|
| `dotnet build` | Compile the solution |
| `dotnet test` | Run all tests (unit + integration) |
| `dotnet test --filter "Category=Unit"` | Unit tests only (no Docker needed) |
| `dotnet ef database update` | Apply pending EF Core migrations |
| `dotnet ef migrations add <Name>` | Create a new migration |

---

## Architecture

The backend follows Clean Architecture. Understand the layer rules before writing any code:

```
Api           → HTTP layer only (controllers, middleware)
Application   → Business logic, service interfaces — zero infrastructure references
Domain        → Entities, value objects, events — no dependencies at all
Infrastructure → EF Core, HTTP clients (AI, MCP, sidecar, Qdrant)
```

**The build enforces this**: `Application.csproj` cannot reference `Infrastructure.csproj`. A violation is a compile error, not just a code review comment.

Full architecture detail: [TECHNICAL.md](../../TECHNICAL.md)

---

## Core Technology References

### ASP.NET Core 10

- [ASP.NET Core fundamentals](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/) — middleware, DI, configuration
- [Minimal APIs vs. Controllers](https://learn.microsoft.com/en-us/aspnet/core/tutorials/min-web-api) — the project uses controller-based APIs

### C# 14

- [C# language reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/) — official docs
- [C# programming guide](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/) — patterns and concepts

### Entity Framework Core 10

- [EF Core docs](https://learn.microsoft.com/en-us/ef/core/) — querying, migrations, relationships
- [Testcontainers for .NET](https://dotnet.testcontainers.org/) — how integration tests spin up a real Postgres

### Keycloak JWT validation

- The `Api` layer validates JWTs via Keycloak's JWKS endpoint
- Claims mapping: `keycloak_user_id`, `github_username`, `roles` — see `Api/Program.cs`
- Never write custom JWT parsing — the middleware handles it

### Clean Architecture

- [Clean Architecture by Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html) — the conceptual foundation
- [Dependency Inversion in practice](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/architectural-principles#dependency-inversion) — why Application cannot reference Infrastructure

---

## SOLID Enforcement

These rules are enforced in every PR review:

| Principle | Rule |
|---|---|
| SRP | Controllers handle HTTP only. Services handle business logic only. |
| OCP | Add features via new implementations, not by modifying existing classes. |
| LSP | No `NotImplementedException` anywhere. |
| ISP | No interface with more than 5 methods. |
| DIP | Application references only interfaces, never concrete implementations. |

---

## Testing

- [xUnit docs](https://xunit.net/docs/getting-started/netcore/cmdline) — test runner
- [Testcontainers .NET](https://dotnet.testcontainers.org/) — integration tests with real Postgres
- [NSubstitute](https://nsubstitute.github.io/) — mocking framework (preferred over Moq in this codebase)
- Coverage target: 80% line coverage. Run `dotnet test --collect:"XPlat Code Coverage"`.

---

## Useful Tools

- [Rider](https://www.jetbrains.com/rider/) or [VS Code with C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit) — recommended IDEs
- [EF Core Power Tools](https://marketplace.visualstudio.com/items?itemName=ErikEJ.EFCorePowerTools) — visualise your data model
- [REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) — VS Code extension for testing API endpoints from `.http` files
- [Postman](https://www.postman.com/) — manual API testing
