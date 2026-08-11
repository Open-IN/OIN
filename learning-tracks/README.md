# OIN Learning Tracks

These tracks define the progression path for community volunteers contributing to the OIN platform. Each track maps directly to a part of the real production codebase — there are no toy exercises here.

---

## Before You Pick a Track

**Complete the prerequisites first.** Every contributor — regardless of track — must complete all three modules:

| Module | Topic |
|---|---|
| [1 — Agile & GitHub Projects](prerequisites/agile-github-projects.md) | How OIN plans and tracks work, writing issues, using the project board |
| [2 — Git & GitHub](prerequisites/git-github.md) | Clone, branch, commit, PR, and write Markdown documents |
| [3 — AI & LLM Basics](prerequisites/ai-llm-basics.md) | How the platform's AI works, prompting, model-agnostic design, BYOK |

Full details: [prerequisites/](prerequisites/README.md)

---

## How Tracks Work

Every track has three levels:

| Level | What it means |
|---|---|
| **Beginner** | You're oriented to the codebase. Issues are scoped to a single file or function. A maintainer will pair-review with you. |
| **Intermediate** | You work across a layer boundary (e.g. controller → service → repository). You write tests. Review is async. |
| **Advanced** | You design and implement cross-service features. You review other contributors' PRs. You help maintain the track. |

Progress is earned through merged PRs, not time served.

---

## Pick Your Track

| Track | Codebase area | Primary skills |
|---|---|---|
| [Frontend](frontend/README.md) | `src/frontend/`, `src/web/` | TypeScript, Next.js, React, TailwindCSS |
| [Backend](backend/README.md) | `src/backend/`, `src/mcp/` | C# 14, ASP.NET Core 10, Clean Architecture |
| [AI Engineering](ai-engineering/README.md) | `sidecar/` | Python, LangGraph, RAG, Qdrant, BYOK |
| [DevOps](devops/README.md) | `swarm/`, `traefik/`, `.github/`, `keycloak/` | Docker Swarm, Traefik, GitHub Actions, Keycloak |
| [Product & Design](product-design/README.md) | `src/web/`, `docs/` | UX, brand, content, community |
| [Product Management](product-management/README.md) | GitHub Issues & Projects, `docs/` | Specs, roadmap, user research, prioritisation |
| [QA](qa/README.md) | `tests/`, all service test suites | xUnit, Jest, pytest, Playwright, test strategy |
| [Digital Marketing](digital-marketing/README.md) | `src/web/`, social, SEO | Content, SEO, community growth, analytics |

Not sure where to start? Read [COMMUNITY.md](../COMMUNITY.md), then pick the track closest to your current skills.

---

## Resources

Department-specific setup guides and reference materials live in [resources/](../resources/).

---

## How to Get Your First Issue

1. Pick a track and read its README.
2. Open the issues list and filter by your track label (`fe`, `be`, `ai-engineering`, `devops`, `design`).
3. Find a `good first issue` that interests you and comment to claim it.
4. A maintainer will assign it to you within 24 hours.

See [CONTRIBUTING.md](../CONTRIBUTING.md) for the full workflow.
