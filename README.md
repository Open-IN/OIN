# Open Intelligence Network (OIN)

**Learn by building real software. Starting in Nigeria. Built for the world.**

[![Backend CI](https://github.com/Open-IN/OIN/actions/workflows/dotnet-backend.yml/badge.svg)](https://github.com/Open-IN/OIN/actions/workflows/dotnet-backend.yml)
[![Frontend CI](https://github.com/Open-IN/OIN/actions/workflows/frontend.yml/badge.svg)](https://github.com/Open-IN/OIN/actions/workflows/frontend.yml)
[![Sidecar CI](https://github.com/Open-IN/OIN/actions/workflows/sidecar.yml/badge.svg)](https://github.com/Open-IN/OIN/actions/workflows/sidecar.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![PRs Welcome](https://img.shields.io/badge/PRs-welcome-brightgreen.svg)](CONTRIBUTING.md)

---

## What is OIN?

OIN is an open-source mentorship platform where learners gain real-world experience by contributing to a real production codebase — not toy projects. AI generates personalised GitHub issues as learning tasks. Merged PRs are your credentials.

> Talent is everywhere. Structured opportunity is not. We're fixing that.

Read the full mission in [COMMUNITY.md](COMMUNITY.md) and the complete architecture in [TECHNICAL.md](TECHNICAL.md).

---

## Features

- **GitHub-as-curriculum** — AI generates tasks as real issues; your PRs are your transcript
- **Personalised learning paths** — personality and skill assessment routes you to the right track
- **AI coding assistant** — in-browser hints and code review on every PR
- **App generation** — describe an app, get a live deployment in seconds (builder mode)
- **Model-agnostic** — swap any AI provider (Gemini, Claude, OpenAI, etc.) via a single env var
- **Bring Your Own Keys (BYOK)** — users can supply their own AI API keys; platform quota is the fallback
- **Open by default** — codebase, curriculum, and processes all public

---

## Architecture at a Glance

```
Browser (Next.js)  →  .NET 10 API  →  MCP Server (GitHub ops)
                   →  Deep Agents Sidecar (Python / LangGraph)
                   →  Qdrant (vector store / RAG)

Identity: Keycloak (OIDC)
Compute:  Docker Swarm + Traefik
Storage:  PostgreSQL 16
```

11 services, all containerised. See [TECHNICAL.md](TECHNICAL.md) for sequence diagrams, API contracts, and the full service breakdown.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Frontend (app) | Next.js 14, React 18, TypeScript, TailwindCSS, Monaco Editor |
| Frontend (web) | Next.js 14, TypeScript, TailwindCSS |
| Backend API | ASP.NET Core 10, C# 14, EF Core 10, Clean Architecture |
| MCP Server | ASP.NET Core 10, C# 14, Octokit.NET |
| AI Sidecar | Python 3.11, FastAPI, LangGraph |
| Identity | Keycloak 24.x (OIDC / JWT) |
| AI (default) | Gemini 2.5 Flash (task gen) · Claude Sonnet (app gen) — both swappable |
| Vector Store | Qdrant |
| Database | PostgreSQL 16 |
| Infra | Docker Swarm, Traefik v3, GitHub Actions |

---

## Getting Started (Local Dev)

### Prerequisites

- Docker Desktop (with Swarm mode: `docker swarm init`)
- .NET 10 SDK
- Node.js 20+
- Python 3.11+
- A GitHub App (for MCP server — see [TECHNICAL.md](TECHNICAL.md))
- An AI provider API key (any OpenAI-compatible provider works)

### 1. Clone and configure

```bash
git clone https://github.com/Open-IN/OIN.git
cd platform
cp .env.example .env
# Set your AI provider, GitHub App, and database credentials
```

### 2. Start the core stack

```bash
docker compose -f docker-compose.dev.yml up -d
```

Starts PostgreSQL, Keycloak, and Qdrant. The Keycloak realm is pre-seeded from `keycloak/realms/`.

### 3. Run the services

```bash
# Backend API
cd src/backend && dotnet run --project Api

# MCP Server
cd src/mcp && dotnet run

# AI Sidecar
cd sidecar && pip install -r requirements.txt && uvicorn main:app --reload

# Frontend (app)
cd src/frontend && npm install && npm run dev

# Marketing site
cd src/web && npm install && npm run dev
```

App runs at `http://localhost:3000`. Marketing site at `http://localhost:3001`.

---

## Community & Volunteering

OIN runs on volunteer contributors. Whether you write code, design interfaces, document systems, or mentor others — there is a place for you.

### Start here — prerequisites

Before picking a track, every contributor completes three shared modules:

| Module | What you'll learn |
|---|---|
| [Agile & GitHub Projects](learning-tracks/prerequisites/agile-github-projects.md) | How OIN's project board works, writing issues, async Scrum |
| [Git & GitHub](learning-tracks/prerequisites/git-github.md) | Clone, branch, commit, PR workflow, writing Markdown |
| [AI & LLM Basics](learning-tracks/prerequisites/ai-llm-basics.md) | How the platform's AI works, prompting, BYOK |

### Pick your track

| Department | What you'll work on |
|---|---|
| [Frontend](learning-tracks/frontend/README.md) | Next.js app, marketing site, design system |
| [Backend](learning-tracks/backend/README.md) | .NET 10 API, MCP server, clean architecture |
| [AI Engineering](learning-tracks/ai-engineering/README.md) | LangGraph agents, RAG pipeline, Qdrant, BYOK |
| [DevOps](learning-tracks/devops/README.md) | Docker Swarm, Traefik, CI/CD, Keycloak |
| [Product & Design](learning-tracks/product-design/README.md) | UX, brand, content, community |
| [Product Management](learning-tracks/product-management/README.md) | Specs, roadmap, user research, prioritisation |
| [QA](learning-tracks/qa/README.md) | Test strategy, bug reports, E2E, Playwright |
| [Digital Marketing](learning-tracks/digital-marketing/README.md) | SEO, content, community growth, analytics |

Each track has a beginner → intermediate → advanced progression mapped to real GitHub issues. Browse all tracks at [learning-tracks/](learning-tracks/).

**Department resources** (setup guides, references, tooling): [resources/](resources/).

---

## Contributing

We follow a fork → branch → PR workflow. Branch naming, code standards, SOLID enforcement, and test requirements are all in [CONTRIBUTING.md](CONTRIBUTING.md).

First-time contributors: start with issues labelled [`good first issue`](https://github.com/Open-IN/OIN/issues?q=is%3Aopen+label%3A%22good+first+issue%22).

---

## Code of Conduct

This community follows the [Contributor Covenant](CODE_OF_CONDUCT.md). Violations can be reported to **conduct@oin.ng**.

---

## License

[MIT](LICENSE) — free to use, fork, and build on.

---

## Links

- Website: [oin.ng](https://oin.ng)
- Community overview: [COMMUNITY.md](COMMUNITY.md)
- Architecture deep-dive: [TECHNICAL.md](TECHNICAL.md)
- Brand guide: [docs/OIN_Brand_Guide.md](docs/OIN_Brand_Guide.md)
