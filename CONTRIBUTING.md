# Contributing to Open Intelligence Network

Thank you for contributing to OIN. This is a community-built platform — every PR, issue, and review shapes the experience for learners around the world.

Read [COMMUNITY.md](COMMUNITY.md) to understand the mission before diving in.

---

## Table of Contents

- [Code of Conduct](#code-of-conduct)
- [How to Find Work](#how-to-find-work)
- [Development Setup](#development-setup)
- [Branch & PR Workflow](#branch--pr-workflow)
- [Code Standards](#code-standards)
- [Testing Requirements](#testing-requirements)
- [Review Process](#review-process)
- [Getting Help](#getting-help)

---

## Code of Conduct

All contributors are expected to follow the [Code of Conduct](CODE_OF_CONDUCT.md). Be direct and constructive. Harassment of any kind is not tolerated.

---

## How to Find Work

### First-time contributors

Look for issues labelled [`good first issue`](https://github.com/Open-IN/OIN/issues?q=is%3Aopen+label%3A%22good+first+issue%22). These are scoped to a single service and come with clear acceptance criteria.

### Regular contributors

Issues are labelled by department and difficulty:

| Label | Meaning |
|---|---|
| `fe` | Frontend (Next.js, web) |
| `be` | Backend (.NET API, MCP server) |
| `ai-engineering` | Sidecar, RAG, BYOK, model integration |
| `devops` | Infra, CI/CD, Swarm, Traefik |
| `design` | UI, brand, UX |
| `docs` | Documentation, learning materials |
| `good first issue` | Scoped, well-defined, mentored |
| `help wanted` | Any experience level welcome |

**Do not start work on an issue without being assigned.** Comment on the issue to claim it. A maintainer will assign it to you within 24 hours.

### Suggesting new work

Open an issue using the appropriate template before writing any code. PRs without a corresponding issue will be asked to open one before review begins.

---

## Development Setup

Choose your department setup guide:

| Department | Guide |
|---|---|
| Frontend | [resources/frontend/README.md](resources/frontend/README.md) |
| Backend | [resources/backend/README.md](resources/backend/README.md) |
| AI Engineering | [resources/ai-engineering/README.md](resources/ai-engineering/README.md) |
| DevOps | [resources/devops/README.md](resources/devops/README.md) |
| Product & Design | [resources/product-design/README.md](resources/product-design/README.md) |

For a full local stack, see the [Getting Started](README.md#getting-started-local-dev) section in the README.

---

## Branch & PR Workflow

### 1. Fork and clone

```bash
git clone https://github.com/<your-username>/platform.git
cd platform
git remote add upstream https://github.com/Open-IN/OIN.git
```

### 2. Create a branch

Branch names follow this convention:

```
<type>/<issue-number>-<short-description>
```

| Type | Use for |
|---|---|
| `feat` | New feature |
| `fix` | Bug fix |
| `refactor` | Code restructuring (no behaviour change) |
| `docs` | Documentation only |
| `test` | Tests only |
| `chore` | Build, CI, dependency updates |

Examples:
```bash
git checkout -b feat/142-byok-key-storage
git checkout -b fix/87-webhook-handler-null-ref
git checkout -b docs/201-add-backend-learning-track
```

### 3. Make your changes

- Keep commits small and focused. One logical change per commit.
- Write commit messages in the imperative: `Add BYOK key resolver`, not `Added` or `Adding`.
- Reference the issue in the PR description, not in every commit message.

### 4. Before opening a PR

Run the checks for your service:

```bash
# Backend / MCP
cd src/backend && dotnet test
cd src/mcp && dotnet test

# Frontend
cd src/frontend && npm test && npm run type-check

# Sidecar
cd sidecar && pytest

# Marketing site
cd src/web && npm test && npm run type-check
```

### 5. Open a PR

- Use the PR template (auto-loaded when you open a PR).
- Link the issue: `Closes #<issue-number>`.
- Keep the diff focused. One issue per PR.
- Add screenshots or recordings for any UI changes.

---

## Code Standards

### All services

- No secrets in code — use environment variables (see [TECHNICAL.md — Env Vars](TECHNICAL.md))
- No direct GitHub API calls — always go through `IMcpClient`
- No direct Docker/Swarm calls from .NET — always go through `IDeepAgentsClient`
- AI provider calls must use `IAiClient` — never call a provider SDK directly from Application layer

### Backend (.NET)

SOLID principles are enforced at every code review. The rules in short:

| Principle | Rule |
|---|---|
| SRP | Controllers handle HTTP only. Services handle business logic only. Repositories handle data only. |
| OCP | Add features by adding new implementations, not modifying existing classes. |
| LSP | Every interface method must be implemented. No `NotImplementedException`. |
| ISP | No interface with more than 5 methods. Split before you merge. |
| DIP | Application layer has zero references to Infrastructure. All dependencies injected via constructor. |

Full examples in [TECHNICAL.md — SOLID](TECHNICAL.md).

### Frontend (TypeScript / Next.js)

- Functional components only. No class components.
- `useState` for local state. Server components where data fetching allows.
- Tailwind utilities only — no inline `style` props.
- Follow the OIN design system: [docs/OIN_Brand_Guide.md](docs/OIN_Brand_Guide.md).

### AI Sidecar (Python)

- All tool functions must have type annotations.
- Workspace writes must stay within `WORKSPACE_ROOT/<app_name>/` — never escape the jail.
- Prompt construction belongs in `agent.py`, not in tool functions.

---

## Testing Requirements

| Service | Minimum coverage | Test type |
|---|---|---|
| Backend | 80% line coverage | Unit + integration (Testcontainers) |
| MCP Server | 80% line coverage | Unit |
| Sidecar | 70% line coverage | Unit + integration (mock Docker) |
| Frontend | Key user flows | Jest + React Testing Library |

PRs that drop coverage below the threshold will not be merged.

---

## Review Process

1. CI must pass before human review begins.
2. PRs require **1 maintainer approval**.
3. Reviewers will leave inline comments. Address each one before re-requesting review.
4. Once approved, a maintainer will squash-merge. You do not need to squash yourself.

**Review SLA**: Maintainers aim to respond within 48 hours on weekdays.

---

## Getting Help

- **Questions about the codebase**: Open a [Discussion](https://github.com/Open-IN/OIN/discussions) thread.
- **Stuck on an issue**: Comment on the issue and tag a maintainer.
- **Something broken in the dev setup**: Check open issues first, then open a new one with the `setup` label.
- **Code of Conduct concerns**: Email **conduct@oin.ng**.
