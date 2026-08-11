# 📚 Technical Documentation - AI App Generation Platform

> **Learn by Building · Build to Ship**
> A dual-purpose platform that serves learners building sandbox apps as part of guided exercises, and core builders creating real applications they want to ship — both on shared infrastructure, differentiated by an `app_type` flag rather than separate systems.

---

## 📖 Table of Contents

- [Project Overview](#-project-overview)
- [Vision & Core Concept](#-vision--core-concept)
- [App Types & Lifecycle](#-app-types--lifecycle)
- [System Architecture](#-system-architecture)
- [Service Breakdown](#-service-breakdown)
- [User Stories & Use Cases](#-user-stories--use-cases)
- [AI Agent Flow](#-ai-agent-flow)
- [Data Flow](#-data-flow)
- [CI/CD Pipeline](#-cicd-pipeline)
- [GitHub Workflow](#-github-workflow)
- [API Contract Summary](#-api-contract-summary)
- [Tech Stack](#-tech-stack)
- [SOLID Principles Enforcement](#-solid-principles-enforcement)
- [Security Model](#-security-model)
- [Contributing Guide Summary](#-contributing-guide-summary)
- [Environment Variables Reference](#-environment-variables-reference)

---

## 🎯 Project Overview

This platform combines two complementary modes under one roof:

**Edtech mode** — a recursive learning environment where students learn software engineering by contributing to a real production codebase, guided by AI-generated tasks delivered as GitHub issues. The AI acts as the teacher, GitHub is the classroom, Issues are assignments, and PRs are assessments.

**Builder mode** — a Lovable-style app generation experience where users describe what they want to build and the AI generates, runs, and iterates on a real application — deployed to a live subdomain within seconds, with ongoing editing across multiple sessions.

Both modes run on the **same shared infrastructure**: same Docker Swarm cluster, same PostgreSQL database, same Deep Agents sidecar. What differs is the `app_type` flag on each app record, which controls lifecycle policy (TTL vs. scale-to-zero), guardrail strictness, and quota limits — not the underlying machinery.

---

## 🚀 Vision & Core Concept

### The Learning Model (edtech mode)

> **Students learn by doing on a real codebase.**
> **The AI is the teacher. GitHub is the classroom. PRs are the assessments.**

1. **Student registers** → receives first AI-generated GitHub issue
2. **Student creates branch** → implements solution → opens PR
3. **CI runs automatically** → tests execute → AI reviews code
4. **Maintainer approves** → PR merges → issue closes
5. **GitHub webhook fires** → AI generates next task → new issue assigned
6. **Loop continues** → student progresses through modules autonomously

### The Builder Model (project mode)

> **Users describe what they want. The AI builds and deploys it.**
> **Iterate in the same session or come back tomorrow — the app is still there.**

1. **User submits a prompt** describing an app they want built
2. **Deep Agents sidecar** generates the code in a jailed workspace
3. **Agent builds and deploys** the app as a Swarm service on a live subdomain
4. **User iterates** across multiple sessions — the workspace persists, the app scales to zero on idle and wakes on next request
5. **No silent deletion** — project apps are never removed unless the user explicitly deletes them

### Value Propositions

- **Real-world experience**: Students contribute to production code from day one
- **Personalized learning**: AI adapts task difficulty based on student progress, personality assessment, and skill level
- **Immediate feedback**: Automated testing and AI code review on every PR
- **Portfolio building**: All work is open-source and visible on GitHub
- **Scalable education**: One maintainer can oversee hundreds of students
- **Self-paced**: Students work at their own speed with continuous task generation
- **App generation for builders**: Describe an app, get a live running deployment in seconds
- **Persistent projects**: Builder apps scale to zero on idle but wake instantly on demand
- **Model-agnostic AI**: Both task generation and app generation layers work with any LLM provider — swap via env var, no code changes
- **Bring Your Own Keys (BYOK)**: Users can supply their own AI provider API keys; platform falls back to shared quota when none is provided

---

## 🎓🚀 App Types & Lifecycle

Two usage patterns, one platform:

| | `sandbox` (edtech) | `project` (builder) |
|---|---|---|
| **Lifecycle** | Short-lived, tied to a lesson/exercise | Long-lived, iterated on over many sessions |
| **Editing** | Usually one-shot generation | Ongoing edits to the same codebase/workspace |
| **Idle behavior** | TTL expiry → hard teardown, reclaim resources aggressively | Scale-to-zero on idle, wake on next request — never silently deleted |
| **Guardrails** | Stricter `interrupt_on`, tighter quotas — learner-generated code | Looser once a user has an established project |
| **Sharing** | Rarely needs a durable public URL | Durable subdomain by default |

**What "shared infra, not separate systems" means:** the `app_type` column lives on the same build/app record, the same Postgres checkpointer stores Deep Agents state for both, and the same Swarm cluster runs both kinds of containers. The only things that branch on the flag are policy — TTL/cleanup behavior, quota limits, and `interrupt_on` strictness — not infrastructure. This keeps ops simple (one thing to monitor, one thing to scale) while letting the two experiences feel different to the end user.

**Data model additions** (on the existing `apps` table):

```sql
ALTER TABLE apps ADD COLUMN app_type VARCHAR(16) NOT NULL DEFAULT 'sandbox'; -- 'sandbox' | 'project'
ALTER TABLE apps ADD COLUMN last_active_at TIMESTAMPTZ;
ALTER TABLE apps ADD COLUMN expires_at TIMESTAMPTZ; -- set for sandbox, null for project
```

A cleanup worker sweeps `apps` on a schedule:
- `app_type = 'sandbox' AND expires_at < now()` → `docker_stop_tool` + remove the Swarm service and workspace
- `app_type = 'project' AND last_active_at < now() - interval '30 minutes'` → scale the Swarm service to 0 replicas (not delete); a request against its subdomain triggers scaling back to 1 and a short cold-start wait

---

## 🏗️ System Architecture

### High-Level Architecture Diagram

```mermaid
graph TB
    subgraph "Frontend Layer"
        UI[Next.js App<br/>TypeScript + App Router]
        Monaco[Monaco Editor<br/>In-Browser IDE]
    end

    subgraph "Authentication Layer"
        Auth[Keycloak<br/>OIDC Provider]
        AuthDB[(PostgreSQL<br/>Keycloak DB)]
    end

    subgraph "Core Backend Layer"
        API[.NET Web API<br/>ASP.NET Core 10]
    end

    subgraph "MCP Layer"
        MCP[MCP Server<br/>.NET Service]
        MCPTools[Tool Endpoints<br/>GitHub Operations]
    end

    subgraph "App Generation Layer"
        Sidecar[Deep Agents Sidecar<br/>Python + LangGraph]
        Tools[docker_build / docker_run<br/>docker_stop / quota_tools]
    end

    subgraph "Application Layer"
        StudentSvc[Student Service]
        TaskSvc[Task Service]
        ProgressSvc[Progress Service]
        WebhookSvc[Webhook Service]
        AppSvc[App Generation Service]
    end

    subgraph "Infrastructure Layer"
        DB[(PostgreSQL<br/>Main + Checkpoint State)]
        Vector[(Qdrant<br/>Vector Store<br/>Curriculum + Personality)]
        GitHub[GitHub API<br/>Octokit Client]
        Gemini[Google Gemini<br/>2.5 Flash<br/>Task Generation]
    end

    subgraph "Compute Layer"
        Swarm[Docker Swarm<br/>Single node today<br/>N nodes when needed]
        AppContainers[Generated App Containers<br/>resource-capped, placement-constrained]
    end

    subgraph "GitHub Platform"
        Repo[Repository<br/>Issues & PRs]
        Actions[GitHub Actions<br/>CI/CD Pipelines]
        Webhooks[GitHub Webhooks]
    end

    UI -->|HTTP + JWT| API
    Monaco -->|HTTP + JWT| API
    UI -->|OIDC Login| Auth
    Auth -->|Store users/sessions| AuthDB
    Auth -->|Issue JWT| UI

    API -->|Validate JWT via JWKS| Auth
    API -->|Route to| StudentSvc
    API -->|Route to| TaskSvc
    API -->|Route to| ProgressSvc
    API -->|Receive Events| WebhookSvc
    API -->|Generate app| AppSvc

    AppSvc -->|HTTP| Sidecar
    Sidecar -->|Tool loop| Tools
    Tools -->|Swarm API TCP| Swarm
    Swarm -->|Schedule| AppContainers

    StudentSvc -->|Read/Write| DB
    TaskSvc -->|Call MCP| MCP
    ProgressSvc -->|Read/Write| DB
    WebhookSvc -->|Trigger| TaskSvc
    Sidecar -->|Checkpoint state| DB

    MCP -->|Expose Tools| MCPTools
    MCPTools -->|Create Issues| GitHub
    MCPTools -->|Post Comments| GitHub
    MCPTools -->|Manage PRs| GitHub
    MCP -->|Query Progress| DB
    MCP -->|RAG Context| Vector

    Gemini -->|Tool Calling Protocol| MCP
    API -->|Orchestrate task gen| Gemini

    Repo -->|Trigger| Actions
    Repo -->|Fire Events| Webhooks
    Webhooks -->|POST| WebhookSvc
    Actions -->|Call API| API

    style Gemini fill:#4285f4,color:#fff
    style Auth fill:#00688B,color:#fff
    style API fill:#512bd4,color:#fff
    style MCP fill:#ff6b6b,color:#fff
    style UI fill:#000,color:#fff
    style Sidecar fill:#e67e22,color:#fff
    style Swarm fill:#2c3e50,color:#fff
```

### Deployment Topology

**Today — single VPS (manager + build-worker on one box):**

```
                       [ Internet Traffic ]
                                │
                                ▼
                       ┌──────────────────┐
                       │  Traefik Proxy   │  ← auto-discovers Swarm services
                       │  + Let's Encrypt │    via Docker labels; no config reload
                       └────────┬─────────┘
                                │
                    ┌───────────┴────────────┐
                    ▼                         ▼
          ┌──────────────────┐      ┌──────────────────────┐
          │   .NET Web API   │─────▶│  Deep Agents Sidecar  │
          │                  │ HTTP │  (Python, LangGraph)  │
          └──────────────────┘      └──────────┬────────────┘
                                                │ Swarm API (local, TCP)
                                                ▼
                              ┌──────────────────────────────────┐
                              │   Single VPS — Swarm of one       │
                              │   role: manager + build-worker    │
                              │   generated app containers run    │
                              │   here, scheduled by the Swarm    │
                              │   scheduler, resource-capped      │
                              └──────────────────────────────────┘
```

**Later — scale-out (unchanged stack, additional nodes joined):**

```
                       [ Internet Traffic ]
                                │
                                ▼
                       ┌──────────────────┐
                       │  Traefik Proxy   │  (Traffic Node — Manager)
                       │  + Let's Encrypt │
                       └────────┬─────────┘
                                │
                    ┌───────────┴────────────┐
                    ▼                         ▼
          ┌──────────────────┐      ┌──────────────────────┐
          │   .NET Web API   │─────▶│  Deep Agents Sidecar  │
          │  (Traffic Node)  │ HTTP │  (Python, LangGraph)  │
          └──────────────────┘      └──────────┬────────────┘
                                                │ Swarm API (TCP/TLS)
                                                ▼
                              ┌──────────────────────────────────┐
                              │        Docker Swarm Cluster       │
                              │  ┌───────────┐   ┌───────────┐   │
                              │  │ Build Node │   │ Build Node │   │
                              │  │     1      │   │     2      │  │
                              │  └───────────┘   └───────────┘   │
                              │   generated app containers run    │
                              │   here, scheduled automatically   │
                              └──────────────────────────────────┘
```

Scaling is a `docker swarm join` on a new box plus a node label — no code or config changes.

### Architecture Principles

- **Dual-purpose on shared infra**: `app_type` flag controls policy, not infrastructure — one Swarm, one Postgres, one sidecar
- **Separation of Concerns**: Authentication, business logic, AI operations, GitHub integrations, and app generation are decoupled
- **Clean Architecture**: .NET backend follows strict layering (Api → Application → Domain → Infrastructure)
- **MCP as Separate Service**: GitHub operations isolated in dedicated MCP server for security and scalability
- **Deep Agents for app generation**: In-process Python tool loop with full programmatic control — no subprocess spawning
- **Zero Secrets in AI**: Neither Gemini nor Deep Agents receive credentials; tool execution happens in trusted services
- **Keycloak for identity**: Standard OIDC — no custom auth code, no custom JWT issuance; .NET backend validates tokens via the Keycloak JWKS endpoint
- **Traefik for routing**: Service discovery via Docker labels — new generated apps are routed automatically without config reloads; wildcard TLS via Let's Encrypt built in
- **Postgres as single checkpointer**: Deep Agents state lives in Postgres so any sidecar instance can resume any in-flight build

---

## 🔧 Service Breakdown

### 1. Keycloak (Identity Provider)

**Technology**: Keycloak 24.x (runs as a Docker container — no custom auth code)

**Purpose**: Standard OpenID Connect (OIDC) identity provider. Handles all user registration, login, token issuance, refresh, and session management. The platform writes zero authentication code — Keycloak is configured, not built.

**Responsibilities**:
- User registration and account management (via Keycloak's built-in registration flow or Admin REST API)
- Login via standard OIDC Authorization Code flow
- JWT access token and refresh token issuance (RS256 signed)
- Token refresh and revocation
- User roles: `student`, `maintainer` — assigned in Keycloak and included as claims in the JWT
- User attributes: `github_username` stored as a custom Keycloak user attribute, surfaced in token claims via a protocol mapper

**How .NET backend validates tokens**:
- ASP.NET Core JWT middleware pointed at Keycloak's OIDC discovery endpoint
- Validates signature via JWKS, checks `iss`, `aud`, `exp` — no calls to Keycloak during requests
- No shared secret needed; Keycloak's public key is fetched once at startup and cached

```csharp
// Program.cs — Keycloak OIDC validation
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["KEYCLOAK_AUTHORITY"];
        // e.g. https://auth.yourdomain.com/realms/ai-learning-platform
        options.Audience = "dotnet-backend";
        options.TokenValidationParameters.ValidateIssuerSigningKey = true;
    });
```

**How the frontend authenticates**:
- Next.js uses `next-auth` with the Keycloak OIDC provider
- Authorization Code + PKCE flow; tokens stored server-side in an encrypted session cookie
- Access token forwarded as `Authorization: Bearer` to the .NET backend

**Standard OIDC endpoints** (provided by Keycloak, not custom-built):

| Flow | Endpoint |
|------|----------|
| Authorization | `GET /realms/{realm}/protocol/openid-connect/auth` |
| Token exchange | `POST /realms/{realm}/protocol/openid-connect/token` |
| Token refresh | `POST /realms/{realm}/protocol/openid-connect/token` (`grant_type=refresh_token`) |
| User info | `GET /realms/{realm}/protocol/openid-connect/userinfo` |
| JWKS (public keys) | `GET /realms/{realm}/protocol/openid-connect/certs` |
| OIDC discovery | `GET /realms/{realm}/.well-known/openid-configuration` |

**Realm configuration**:
- Realm: `ai-learning-platform`
- Clients: `nextjs-frontend` (public, PKCE), `dotnet-backend` (bearer-only)
- Roles: `student`, `maintainer`
- User attributes: `github_username` → mapped to JWT claim via protocol mapper

**Data Store**: Dedicated PostgreSQL database (`keycloak` DB) — managed entirely by Keycloak

---

### 2. .NET Web API Backend (Core Service)

**Technology**: ASP.NET Core 10, C# 14, EF Core 10

**Architecture Layers**:

**Api Layer**:
- Controllers (HTTP handling only)
- Middleware (JWT validation via Keycloak JWKS, exception handling, logging)
- Dependency injection registration

**Application Layer**:
- Service interfaces: `IStudentProgressService`, `ITaskGenerationService`, `IGitHubWebhookService`, `IAppGenerationService`
- Command/Query handlers (optional CQRS)
- Business logic orchestration
- Zero infrastructure references

**Domain Layer**:
- Entities: `Student`, `Module`, `Task`, `ProgressRecord`, `App`
- Value objects: `GitHubUsername`, `ModuleLevel`, `TaskDifficulty`, `AppType`
- Domain events: `TaskCompleted`, `ModuleAdvanced`, `AppDeployed`, `AppScaledToZero`
- Business rules and invariants

**Infrastructure Layer**:
- EF Core DbContext and repositories
- Gemini client (`IGeminiClient` implementation) — used for educational task generation
- Deep Agents sidecar client (`IDeepAgentsClient` implementation) — used for app generation
- Qdrant vector store client (`IVectorStoreService`)
- External service integrations

**Responsibilities**:
- Orchestrate AI interactions with Gemini for edtech task generation
- Delegate app generation requests to Deep Agents sidecar
- Manage student progress, module tracking, task history
- Manage app records (`app_type`, `last_active_at`, `expires_at`)
- Receive and process GitHub webhook events
- Retrieve RAG context from vector store
- Enforce SOLID principles across all layers
- **Delegate GitHub operations to MCP server**
- **Delegate app builds and deployments to Deep Agents sidecar**

**Data Store**: PostgreSQL (students, modules, progress, tasks, apps, audit logs)

---

### 3. MCP Server (GitHub Operations Service)

**Technology**: ASP.NET Core 10, C# 14, Octokit.NET

**Purpose**: Separate service implementing Model Context Protocol (MCP) for GitHub operations. Used by the edtech flow — Gemini requests tool calls, .NET backend forwards them here.

**Controllers**:
- `McpToolsController`: Exposes MCP-compatible tool endpoints
- Health check endpoints

**Services**:
- `GitHubService`: Wraps Octokit.NET for GitHub API operations
- `ToolExecutionService`: Validates and executes tool calls from Gemini

**Available Tools**:

| Tool Name | Endpoint | Description | GitHub API |
|-----------|----------|-------------|-----------|
| `create_github_issue` | `POST /mcp/tools/create-issue` | Create and assign issue | `POST /repos/{owner}/{repo}/issues` |
| `add_github_comment` | `POST /mcp/tools/add-comment` | Comment on issue/PR | `POST /repos/{owner}/{repo}/issues/{number}/comments` |
| `get_pr_diff` | `POST /mcp/tools/get-pr-diff` | Retrieve PR file changes | `GET /repos/{owner}/{repo}/pulls/{number}/files` |
| `update_issue_labels` | `POST /mcp/tools/update-labels` | Add/remove labels | `PATCH /repos/{owner}/{repo}/issues/{number}` |
| `close_issue` | `POST /mcp/tools/close-issue` | Close issue | `PATCH /repos/{owner}/{repo}/issues/{number}` |

**Security**:
- **Internal service only**: Not publicly routable
- GitHub App token stored in environment variables
- Service-to-service authentication token in `X-Service-Token` header
- All requests validated as originating from trusted .NET backend

**Data Store**: None (stateless service, uses GitHub as source of truth)

---

### 4. Deep Agents Sidecar (App Generation Service)

**Technology**: Python, FastAPI, LangGraph, docker-py

**Purpose**: In-process code-generation and deployment harness. Owns the tool loop for building and running generated apps — no subprocess spawning, full programmatic control, model-agnostic.

**Why Deep Agents over a CLI agent**:
- No fresh OS process per build; the tool loop runs in-process
- Full programmatic control: quota checks and DB writes can be injected as tools in the same loop
- Model-agnostic: swap `model="anthropic:claude-sonnet-4-6"` for any LangChain-compatible chat model with no code changes to the tool layer

**Architecture**:

```
sidecar/
├── main.py          # FastAPI entrypoint — exposes /generate and /health
├── agent.py         # Deep Agents graph + custom tools
├── tools/
│   ├── docker_tools.py   # docker_build / docker_run / docker_stop
│   └── quota_tools.py    # check_user_quota, record_build
└── requirements.txt
```

**Agent construction** (policy branches on `app_type`, not toolset):

```python
from deepagents import create_deep_agent
from langgraph.checkpoint.postgres.aio import AsyncPostgresSaver
from tools.docker_tools import docker_build_tool, docker_run_tool, docker_stop_tool
from tools.quota_tools import check_user_quota, record_build

def build_agent(app_type: str):
    return create_deep_agent(
        model="anthropic:claude-sonnet-4-6",  # swappable via env var
        tools=[docker_build_tool, docker_run_tool, docker_stop_tool, check_user_quota, record_build],
        system_prompt=(
            "You generate small web apps per user request, write them to your "
            "workspace, verify they run and listen on port 3000, then hand off "
            "to the docker_build and docker_run tools. Never exceed the "
            "workspace path you're given."
        ),
        # sandbox: pause before every shell execution (learner code, no established trust)
        # project: pause only before edits to an already-deployed, previously-approved app
        interrupt_on={"execute": True} if app_type == "sandbox" else {"execute": False, "edit_file": True},
    )
```

**Docker tools** — deploy as Swarm services with Traefik labels so routing is registered automatically:

```python
import docker

client = docker.DockerClient(base_url="tcp://<MANAGER_IP>:2377", tls=True)

def docker_run_tool(app_name: str, domain: str, replicas: int = 1) -> str:
    """Deploy or wake the generated app as a Swarm service.
    Traefik labels register the subdomain route automatically — no config reload needed.
    replicas=0 scales project apps to zero on idle; replicas=1 wakes them."""
    client.services.create(
        image=f"custom_{app_name}",
        name=app_name,
        networks=["ai_platform_network"],
        constraints=["node.labels.role==build-worker"],
        resources={"Limits": {"NanoCPUs": 500_000_000, "MemoryBytes": 256 * 1024 * 1024}},
        mode=docker.types.ServiceMode("replicated", replicas=replicas),
        labels={
            "traefik.enable": "true",
            f"traefik.http.routers.{app_name}.rule": f"Host(`{app_name}.{domain}`)",
            f"traefik.http.routers.{app_name}.tls": "true",
            f"traefik.http.routers.{app_name}.tls.certresolver": "letsencrypt",
            f"traefik.http.services.{app_name}.loadbalancer.server.port": "3000",
        },
    )
    return f"{app_name} is live at https://{app_name}.{domain}" if replicas > 0 else f"{app_name} scaled to zero"
```

**State** — Postgres checkpointer (required for concurrency and resumability):

```python
from langgraph.checkpoint.postgres.aio import AsyncPostgresSaver

async with AsyncPostgresSaver.from_conn_string(POSTGRES_URL) as checkpointer:
    agent_with_state = agent.with_config(checkpointer=checkpointer)
```

Multiple sidecar instances can serve requests concurrently because state lives in Postgres, not in-process memory.

**Workspace jailing**: The filesystem backend is scoped per app (`/app/workspace/user-generated/{appName}`). `read_file`, `write_file`, and `grep` cannot traverse outside it.

**Concurrency cap**: A semaphore/queue in front of the sidecar limits concurrent builds. Build queue depth and host resource usage are the signals that indicate it's time to join a second Swarm node.

**Endpoints**:
- `POST /generate` → Start or resume a build (`{app_name, prompt, app_type, user_id}`)
- `GET /status/{app_name}` → Check build/run status
- `POST /scale/{app_name}` → Scale replicas (wake or idle project apps)
- `GET /health` → Health check

---

### 5. Traefik (Reverse Proxy & TLS)

**Technology**: Traefik v3 (runs as a Swarm service on the manager node)

**Purpose**: Replaces Nginx. Routes external traffic to the .NET API and to user-generated app subdomains. The key advantage over Nginx for this platform: Traefik auto-discovers Swarm services via Docker labels — when Deep Agents deploys a new app, Traefik starts routing to it immediately with no config reload and no wildcard-resolver tricks.

**Why Traefik over Nginx here**:
- Deep Agents sets Traefik labels on each Swarm service at deploy time; routing is live within seconds
- Built-in Let's Encrypt support including wildcard certs via DNS challenge — no separate Certbot setup
- No `resolver 127.0.0.11` fragility; Traefik reads service state directly from the Swarm API
- Scale-to-zero is visible to Traefik: when a service has 0 replicas, Traefik returns a 503 rather than a silent timeout, making it straightforward to add a wake middleware

**Traefik static configuration** (`traefik/traefik.yml`):

```yaml
entryPoints:
  web:
    address: ":80"
    http:
      redirections:
        entryPoint:
          to: websecure
          scheme: https
  websecure:
    address: ":443"

providers:
  swarm:
    endpoint: "unix:///var/run/docker.sock"
    exposedByDefault: false
    network: ai_platform_network

certificatesResolvers:
  letsencrypt:
    acme:
      email: admin@yourdomain.com
      storage: /letsencrypt/acme.json
      dnsChallenge:
        provider: cloudflare   # swap to route53, digitalocean, etc. as needed
        resolvers:
          - "1.1.1.1:53"

api:
  dashboard: true   # accessible at traefik.yourdomain.com behind auth middleware
```

**Traefik dynamic configuration** — set as Docker labels on each service (shown in `docker-compose.yml` for the .NET API):

```yaml
services:
  traefik:
    image: traefik:v3.0
    ports:
      - "80:80"
      - "443:443"
    volumes:
      - /var/run/docker.sock:/var/run/docker.sock:ro
      - ./traefik/traefik.yml:/traefik.yml:ro
      - traefik_letsencrypt:/letsencrypt
    networks:
      - ai_platform_network
    deploy:
      placement:
        constraints: [node.role == manager]

  webapi:
    image: ai-platform/webapi:latest
    networks:
      - ai_platform_network
    deploy:
      labels:
        - "traefik.enable=true"
        - "traefik.http.routers.webapi.rule=Host(`yourdomain.com`)"
        - "traefik.http.routers.webapi.tls=true"
        - "traefik.http.routers.webapi.tls.certresolver=letsencrypt"
        - "traefik.http.services.webapi.loadbalancer.server.port=8080"

  keycloak:
    image: quay.io/keycloak/keycloak:24
    networks:
      - ai_platform_network
    deploy:
      labels:
        - "traefik.enable=true"
        - "traefik.http.routers.keycloak.rule=Host(`auth.yourdomain.com`)"
        - "traefik.http.routers.keycloak.tls=true"
        - "traefik.http.routers.keycloak.tls.certresolver=letsencrypt"
        - "traefik.http.services.keycloak.loadbalancer.server.port=8080"
```

Generated app services receive their labels from `docker_run_tool` at deploy time (see Service 4 above) — Traefik picks them up automatically.

**Traefik is the only service that requires the Docker socket**. It mounts it read-only (`ro`) on the manager node purely for service-label discovery. The Deep Agents sidecar does not need or use the socket — it talks to the Swarm API over TCP/TLS.

---

### 6. Next.js Frontend

**Technology**: Next.js 14 App Router, TypeScript, React 18, TailwindCSS

**Authentication**: `next-auth` with Keycloak OIDC provider (Authorization Code + PKCE). Access token stored server-side in an encrypted session; forwarded as `Authorization: Bearer` to the .NET backend.

**Features**:
- Student dashboard showing current module, progress percentage, completed tasks
- GitHub issue viewer displaying assigned tasks with labels and descriptions
- PR status tracker with CI check results and review status
- Integrated Monaco code editor for in-browser coding exercises
- AI chat interface for free-form questions and hints
- **App generation UI**: prompt input → live preview of deployed sandbox/project app
- **Project management**: list of a user's project apps with status (running/idle/building)
- Personality assessment interface with interactive questionnaires
- Skill profiling dashboard showing strength areas and improvement opportunities
- Learning material upload interface (PDF, Markdown, code snippets, video links)
- Personalized learning preferences configuration

**Routing**:
- `/` → Landing page
- `/login` → Keycloak OIDC redirect
- `/dashboard` → Student progress overview
- `/tasks` → Assigned GitHub issues
- `/editor` → In-browser code workspace
- `/chat` → AI assistant
- `/apps` → User's generated apps (sandbox history + live projects)
- `/apps/new` → App generation prompt interface
- `/apps/{appName}` → Live preview and iteration for a project app
- `/profile` → Student profile with personality and skills
- `/materials` → Upload and manage custom learning materials
- `/assessment` → Initial personality and skill assessment

---

### 7. Google Gemini (AI Layer — Edtech Task Generation)

**Model**: Gemini 2.5 Flash

**Scope**: Used exclusively for the edtech learning loop — generating GitHub issues, reviewing PRs, providing hints. App generation uses Deep Agents (see Service 4).

**Integration Method**: Tool calling (function calling) via MCP protocol

**Available Tools** (exposed by MCP server):

| Tool Name | Description | Parameters |
|-----------|-------------|------------|
| `get_student_progress` | Retrieve student's current module, level, completed tasks | `student_id: string` |
| `get_student_personality` | Retrieve student's personality profile and learning preferences | `student_id: string` |
| `get_student_skills` | Retrieve student's skill assessment and proficiency levels | `student_id: string` |
| `list_students_by_module` | Get all students in a specific module | `module_name: string` |
| `create_github_issue` | Create and assign a learning task issue | `title, body, assignee, labels[], milestone` |
| `add_github_comment` | Post a comment on an issue or PR | `issue_number: int, comment: string` |
| `get_curriculum_context` | Query vector store for module content | `module_name, student_level` |
| `get_student_materials` | Query vector store for student's uploaded materials | `student_id, topic` |
| `get_pr_diff` | Retrieve PR file changes for code review | `pr_number: int` |

**Security**:
- Gemini never receives secrets (API keys, tokens, connection strings)
- All tool execution happens in MCP server
- Tool calls logged with trace ID for audit trail
- Rate limiting on AI endpoints to prevent abuse

---

### 8. Docker Swarm (Compute Layer)

**Purpose**: Schedules, resource-caps, and network-isolates generated app containers. Replaces the raw Docker socket mount approach.

**Day-one setup** (single VPS becomes a Swarm of one):

```bash
docker swarm init --advertise-addr <VPS_IP>
docker node update --label-add role=build-worker $(docker node ls -q)
```

**Adding a second node** (when load warrants it):

```bash
# On the new VPS
docker swarm join --token <WORKER_TOKEN> <MANAGER_IP>:2377
docker node update --label-add role=build-worker <NEW_NODE_ID>
```

The sidecar, Traefik config, and .NET API are untouched by this operation.

**Swarm stack shape** (`swarm/stack.yml`) — illustrates the deployment pattern; real services are created dynamically by `docker_run_tool`:

```yaml
version: '3.8'
services:
  example-generated-app:
    image: custom_app1:latest
    deploy:
      replicas: 1
      placement:
        constraints: [node.labels.role == build-worker]
      resources:
        limits:
          cpus: "0.5"
          memory: 256M
      labels:
        - "traefik.enable=true"
        - "traefik.http.routers.example-generated-app.rule=Host(`example-generated-app.yourdomain.com`)"
        - "traefik.http.routers.example-generated-app.tls=true"
        - "traefik.http.routers.example-generated-app.tls.certresolver=letsencrypt"
        - "traefik.http.services.example-generated-app.loadbalancer.server.port=3000"
    networks:
      - ai_platform_network

networks:
  ai_platform_network:
    driver: overlay
    attachable: true
```

The overlay network (`driver: overlay`) enables cross-node service-to-service communication. Traefik, running on the manager, resolves service names across the overlay to whichever build node the container landed on.

---

### 9. GitHub (Repository & Task Management)

**Repository Structure**: Single shared public open-source repository

**Branch Strategy**:
- `main` → Production releases (protected)
- `develop` → Integration branch (protected)
- `feature/issue-{number}-{description}` → Student work branches

**Issue Management**:
- Issues represent learning tasks assigned to students
- Labels: module (e.g., `module:dotnet-basics`), difficulty, language
- Body: Markdown with acceptance criteria, hints, resources

**GitHub App**:
- Token type: GitHub App installation token (not personal access token)
- Permissions: Issues (R/W), Pull Requests (R/W), Contents (R), Webhooks (R)
- **Token stored only in MCP server** (never in .NET backend or sidecar)

---

### 10. Vector Store (RAG)

**Technology**: Qdrant (or pgvector for early stage)

**Data Stored**:
- Curriculum module descriptions
- Task templates by difficulty level
- Concept explanations and code examples
- Learning objectives and acceptance criteria patterns
- Student personality profiles
- Student skill assessments
- Custom student-uploaded course materials

**Query Flow** (edtech task generation):
1. Student's current module, level, personality, and skills retrieved from DB
2. Student's uploaded materials retrieved from vector store
3. Vector search executed: `"Generate task for {module} at {level} for {personality_type} learner"`
4. Top 5 most relevant chunks retrieved
5. Chunks injected into Gemini prompt as RAG context
6. Gemini generates personalized task

**Embedding Model**: `text-embedding-004` (Google) or `all-MiniLM-L6-v2`

---

### 11. Database (PostgreSQL)

**Dual role**: Persists all platform data AND stores Deep Agents checkpoint state for in-flight builds. Keycloak runs its own separate database instance.

**Schema Overview**:

**Students Table**:
- `id` (UUID, PK)
- `keycloak_user_id` (string, unique — links to Keycloak user; replaces local credential storage)
- `github_username` (string, unique)
- `email` (string, unique)
- `current_module_id` (FK)
- `level` (enum: beginner, intermediate, advanced)
- `personality_vector_id` (string, references Qdrant)
- `skill_vector_id` (string, references Qdrant)
- `learning_preferences` (JSONB)
- `created_at`, `updated_at`

**Apps Table**:
- `id` (UUID, PK)
- `user_id` (FK → students.id)
- `name` (string, unique — used as Swarm service name and subdomain)
- `app_type` (VARCHAR(16): `'sandbox'` | `'project'`)
- `status` (enum: building, running, idle, failed, deleted)
- `workspace_path` (string — jailed path for Deep Agents)
- `last_active_at` (TIMESTAMPTZ)
- `expires_at` (TIMESTAMPTZ — set for sandbox, null for project)
- `created_at`, `updated_at`

**Modules Table**:
- `id` (UUID, PK)
- `name` (string, unique)
- `description` (text)
- `order` (int)
- `prerequisites` (JSON array of module IDs)

**Tasks Table**:
- `id` (UUID, PK)
- `student_id` (FK)
- `github_issue_number` (int, unique)
- `title` (string)
- `status` (enum: assigned, in_progress, completed)
- `difficulty` (enum)
- `assigned_at`, `completed_at`

**ProgressRecords Table**:
- `id` (UUID, PK)
- `student_id` (FK)
- `module_id` (FK)
- `tasks_completed` (int)
- `total_tasks` (int)
- `started_at`, `completed_at`

**AuditLogs Table**:
- `id` (UUID, PK)
- `trace_id` (string)
- `action` (string: `task_generated`, `pr_reviewed`, `github_operation`, `app_generated`, `app_deployed`, `app_scaled`, `personality_assessed`, `material_uploaded`)
- `actor` (string: `gemini`, `deep_agents`, `maintainer`, `student`, `mcp_server`, `cleanup_worker`)
- `payload` (JSONB)
- `created_at`

**StudentMaterials Table**:
- `id` (UUID, PK)
- `student_id` (FK)
- `title` (string)
- `content` (text)
- `content_type` (enum: pdf, markdown, video_link, code_snippet)
- `vector_id` (string, references Qdrant)
- `uploaded_at`, `updated_at`

**PersonalityAssessments Table**:
- `id` (UUID, PK)
- `student_id` (FK)
- `assessment_type` (enum: initial_survey, behavioral_analysis, ui_interaction)
- `raw_data` (JSONB)
- `personality_traits` (JSONB)
- `assessed_at`

---

## 👥 User Stories & Use Cases

### Key User Stories

#### Student Stories (edtech mode)

1. **As a student**, I want to receive a GitHub issue with a clearly scoped learning task so I know exactly what to build next.
   - **Acceptance**: Issue contains title, description, acceptance criteria, hints, and resource links

2. **As a student**, I want CI to automatically run my tests when I open a PR so I get immediate feedback on correctness.
   - **Acceptance**: GitHub Actions executes within 5 minutes of PR creation and posts status

3. **As a student**, I want Gemini to review my PR and post comments so I get AI feedback before human review.
   - **Acceptance**: AI review posted within 10 minutes

4. **As a student**, I want my next task automatically assigned when I close an issue so I never have to wait for a teacher.
   - **Acceptance**: New issue created and assigned within 2 minutes of PR merge

5. **As a student**, I want to build a sandbox app as part of a lesson so I can apply concepts immediately.
   - **Acceptance**: Sandbox app generated and running on a live HTTPS URL within 60 seconds; auto-cleaned when TTL expires

6. **As a student**, I want to upload my own learning materials so the AI can create tasks based on my preferred resources.
   - **Acceptance**: File upload successful, material vectorized within 5 minutes, AI incorporates in next task

7. **As a student**, I want the AI to understand my learning style so tasks match how I learn best.
   - **Acceptance**: Personality assessment captured, task difficulty and style adapt accordingly

#### Builder Stories (project mode)

8. **As a builder**, I want to describe an app and have it generated and deployed immediately so I can see it running without any setup.
   - **Acceptance**: App deployed to `https://{appName}.yourdomain.com` within 90 seconds of prompt submission

9. **As a builder**, I want to iterate on my app across multiple sessions so I can build something real over time.
   - **Acceptance**: Workspace persists between sessions; app wakes from idle on next request with <30s cold start

10. **As a builder**, I want my app to scale to zero when I'm not using it so I'm not consuming resources unnecessarily.
    - **Acceptance**: App scales to 0 replicas after 30 minutes of idle; scales back to 1 on next request

11. **As a builder**, I want a durable HTTPS subdomain for my project app so I can share it with others.
    - **Acceptance**: `https://{appName}.yourdomain.com` remains stable across idle cycles and restarts

#### Maintainer Stories

12. **As a maintainer**, I want to trigger bulk task generation for all students in a module.
    - **Acceptance**: Single API call generates tasks for all students in specified module

13. **As a maintainer**, I want all AI actions logged with audit trails so I can review what the AI did and why.
    - **Acceptance**: Every Gemini and Deep Agents tool call logged with trace ID, timestamp, input/output

14. **As a maintainer**, I want to view build queue depth and host resource usage so I know when to add a Swarm node.
    - **Acceptance**: Dashboard shows current in-flight builds, CPU/RAM on each Swarm node

---

## 🤖 AI Agent Flow

### AI Task Generation Sequence (edtech mode)

```mermaid
sequenceDiagram
    autonumber
    participant M as Maintainer/System
    participant API as .NET Backend
    participant DB as PostgreSQL
    participant VS as Vector Store
    participant Gemini as Gemini 2.5 Flash
    participant MCP as MCP Server
    participant GH as GitHub API
    participant Student as Student

    M->>API: POST /api/tasks/generate {student_id}
    activate API

    API->>DB: SELECT student, module, level, personality, skills
    DB-->>API: Student profile

    API->>VS: Vector search: curriculum + student materials
    VS-->>API: Top 5 relevant chunks

    API->>Gemini: Prompt: student context + chunks + tools
    activate Gemini
    Gemini-->>API: Tool call: get_student_progress(student_id)
    deactivate Gemini

    API->>DB: SELECT tasks WHERE student_id
    DB-->>API: Completed tasks list

    API->>Gemini: Tool result: {completed: 15, level: "intermediate"}
    activate Gemini
    Gemini-->>API: Tool call: create_github_issue({title, body, assignee, labels})
    deactivate Gemini

    API->>MCP: POST /mcp/tools/create-issue
    activate MCP
    MCP->>GH: POST /repos/{owner}/{repo}/issues
    GH-->>MCP: Issue #42 created
    MCP-->>API: {issue_number: 42, url}
    deactivate MCP

    API->>DB: INSERT INTO tasks (student_id, github_issue_number, status: "assigned")
    API->>DB: INSERT INTO audit_logs (action: "task_generated", actor: "gemini")
    API-->>M: 201 Created {issue_number: 42}
    deactivate API

    GH->>Student: Email: "You've been assigned issue #42"
```

### App Generation Sequence (sandbox/project mode)

```mermaid
sequenceDiagram
    autonumber
    participant User as User
    participant API as .NET Backend
    participant DB as PostgreSQL
    participant Sidecar as Deep Agents Sidecar
    participant Swarm as Docker Swarm
    participant Traefik as Traefik

    User->>API: POST /api/apps/generate {prompt, app_type}
    activate API

    API->>DB: INSERT INTO apps (name, app_type, status: "building", workspace_path)
    API->>Sidecar: POST /generate {app_name, prompt, app_type, user_id}
    activate Sidecar

    Sidecar->>Sidecar: Deep Agents tool loop:<br/>write_file / edit_file / execute<br/>(interrupt_on per app_type)
    Sidecar->>Sidecar: docker_build_tool(app_name, workspace_path)
    Sidecar->>Swarm: Create service with Traefik labels<br/>(constrained to build-worker nodes)
    Swarm-->>Sidecar: Service deployed
    Swarm->>Traefik: Label change detected — route registered automatically

    Sidecar->>DB: UPDATE apps SET status='running', last_active_at=now()
    Sidecar->>DB: INSERT INTO audit_logs (action: "app_deployed", actor: "deep_agents")
    Sidecar-->>API: {app_name, url: "https://appname.yourdomain.com"}
    deactivate Sidecar

    API-->>User: 201 Created {url: "https://appname.yourdomain.com"}
    deactivate API

    User->>Traefik: GET https://appname.yourdomain.com
    Traefik->>Swarm: Route to app service via overlay network
    Swarm-->>User: Live app response
```

### AI Code Review Flow

```mermaid
sequenceDiagram
    autonumber
    participant Student
    participant GH as GitHub
    participant Actions as GitHub Actions
    participant API as .NET Backend
    participant Gemini as Gemini 2.5 Flash
    participant MCP as MCP Server

    Student->>GH: Open PR #45 — Closes #42
    GH->>Actions: Trigger: ai-code-review.yml
    Actions->>API: POST /api/ai/review-pr {pr_number: 45}
    activate API

    API->>MCP: POST /mcp/tools/get-pr-diff {pr_number: 45}
    MCP->>GH: GET /pulls/45/files
    GH-->>MCP: Diff content
    MCP-->>API: {files, changes}

    API->>Gemini: Prompt: review diff for code quality, SOLID, coverage
    Gemini-->>API: Review feedback

    API->>MCP: POST /mcp/tools/add-comment {issue_number: 45, comment: feedback}
    MCP->>GH: POST /issues/45/comments
    GH-->>MCP: Comment posted
    MCP-->>API: Success

    API-->>Actions: 200 OK
    deactivate API
    GH->>Student: Email: "AI reviewed your PR"
```

---

## 📊 Data Flow

### End-to-End Data Flow Diagram

```mermaid
graph LR
    subgraph "Edtech Flow"
        E1[Student Registers]
        E2[AI Generates Issue]
        E3[Student Opens PR]
        E4[AI Reviews Code]
        E5[PR Merged → Next Task]
    end

    subgraph "Builder Flow"
        B1[User Submits Prompt]
        B2[Deep Agents Builds App]
        B3[App Deployed to Swarm]
        B4[User Iterates]
        B5[App Idles → Scale to Zero]
    end

    subgraph "Data Stores"
        AuthDB[(Keycloak DB)]
        MainDB[(Main DB<br/>+ Checkpoint State)]
        VectorDB[(Vector DB)]
        GitHub[(GitHub)]
    end

    subgraph "Processing"
        Keycloak[Keycloak OIDC]
        Backend[.NET API]
        Gemini[Gemini — task gen]
        DeepAgents[Deep Agents — app gen]
        MCP[MCP Server]
        CI[GitHub Actions]
        Swarm[Docker Swarm]
    end

    E1 -->|OIDC login| Keycloak --> AuthDB
    E1 -->|JWT + Profile| Backend --> MainDB
    Backend -->|task gen| Gemini --> VectorDB
    Gemini -->|create_issue tool| MCP --> GitHub --> E2

    E2 --> E3 --> GitHub --> CI --> E4
    CI --> Backend --> MCP --> GitHub
    E4 --> E5 --> Backend --> MainDB
    E5 --> Gemini

    B1 -->|POST /api/apps/generate| Backend
    Backend -->|POST /generate| DeepAgents
    DeepAgents -->|checkpoint| MainDB
    DeepAgents -->|build + deploy| Swarm --> B3
    B3 --> B4 --> DeepAgents
    B4 -->|idle 30min| B5
    B5 -->|wake on request| Swarm

    style Gemini fill:#4285f4,color:#fff
    style DeepAgents fill:#e67e22,color:#fff
    style Backend fill:#512bd4,color:#fff
    style MCP fill:#ff6b6b,color:#fff
    style Swarm fill:#2c3e50,color:#fff
    style Keycloak fill:#00688B,color:#fff
```

---

## 🔄 CI/CD Pipeline

### Pipeline Flow

```mermaid
flowchart TD
    Start([Student Pushes Code]) --> DetectChange{Which Service Changed?}

    DetectChange -->|src/backend/**| DotNetPipeline
    DetectChange -->|src/frontend/**| NextPipeline
    DetectChange -->|src/mcp/**| MCPPipeline
    DetectChange -->|sidecar/**| SidecarPipeline

    subgraph DotNetPipeline [.NET Backend Pipeline]
        DN1[Setup .NET 10 SDK] --> DN2[Restore NuGet] --> DN3[Build] --> DN4[Unit Tests] --> DN5[Integration Tests] --> DN6{Pass?}
        DN6 -->|Yes| DN7[Coverage Report]
        DN6 -->|No| DN8[Fail ❌]
    end

    subgraph NextPipeline [Next.js Frontend Pipeline]
        N1[Setup Node 20] --> N2[npm ci] --> N3[TypeScript Check] --> N4[Jest Tests] --> N5[Build] --> N6{Pass?}
        N6 -->|Yes| N7[Success ✅]
        N6 -->|No| N8[Fail ❌]
    end

    subgraph MCPPipeline [MCP Server Pipeline]
        M1[Setup .NET 10] --> M2[Restore] --> M3[Build] --> M4[Unit Tests] --> M5{Pass?}
        M5 -->|Yes| M6[Success ✅]
        M5 -->|No| M7[Fail ❌]
    end

    subgraph SidecarPipeline [Deep Agents Sidecar Pipeline]
        S1[Setup Python 3.11] --> S2[pip install] --> S3[pytest] --> S4{Pass?}
        S4 -->|Yes| S5[Success ✅]
        S4 -->|No| S6[Fail ❌]
    end

    DN7 --> AIReview[AI Code Review]
    N7 --> AIReview
    M6 --> AIReview
    S5 --> AIReview

    AIReview --> AR1[Call .NET /api/ai/review-pr]
    AR1 --> AR2[Gemini Analyzes Diff via MCP]
    AR2 --> AR3[MCP Posts Review Comment]
    AR3 --> WaitApproval{Maintainer Approval?}

    WaitApproval -->|Yes| Merge[Merge to develop]
    WaitApproval -->|No| RequestChanges[Request Changes] --> Start

    Merge --> Webhook[GitHub Webhook Fires]
    Webhook --> NextTask[Generate Next Task]
    NextTask --> End([New Issue Assigned])

    style AIReview fill:#ea4335,color:#fff
    style Merge fill:#34a853,color:#fff
```

Keycloak has no CI pipeline — it is a pre-built container, configured via realm import JSON checked into the repo, not custom code.

### Pipeline Configuration Files

**`.github/workflows/sidecar.yml`**:
```yaml
name: Deep Agents Sidecar CI
on:
  pull_request:
    paths:
      - 'sidecar/**'
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-python@v5
        with:
          python-version: '3.11'
      - run: pip install -r sidecar/requirements.txt
      - run: pytest sidecar/tests/
```

**`.github/workflows/dotnet-backend.yml`**:
```yaml
name: .NET Backend CI
on:
  pull_request:
    paths:
      - 'src/backend/**'
jobs:
  build-test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '8.0.x'
      - run: dotnet restore
      - run: dotnet build --no-restore
      - run: dotnet test --no-build --collect:"XPlat Code Coverage"
      - uses: codecov/codecov-action@v4
```

**`.github/workflows/ai-code-review.yml`**:
```yaml
name: AI Code Review
on:
  pull_request:
    types: [opened, synchronize]
jobs:
  review:
    runs-on: ubuntu-latest
    steps:
      - name: Call AI Review Endpoint
        run: |
          curl -X POST "${{ secrets.API_URL }}/api/ai/review-pr" \
            -H "Authorization: Bearer ${{ secrets.GITHUB_TOKEN }}" \
            -d '{"pr_number": ${{ github.event.pull_request.number }}}'
```

**`.github/workflows/next-task-assignment.yml`**:
```yaml
name: Next Task Assignment
on:
  pull_request:
    types: [closed]
    branches: [develop]
jobs:
  assign-next:
    if: github.event.pull_request.merged == true
    runs-on: ubuntu-latest
    steps:
      - name: Trigger Next Task
        run: |
          curl -X POST "${{ secrets.API_URL }}/api/tasks/generate-next" \
            -H "Authorization: Bearer ${{ secrets.GITHUB_TOKEN }}" \
            -d '{"pr_number": ${{ github.event.pull_request.number }}}'
```

---

## 🔀 GitHub Workflow

### Branch & PR Conventions

#### Branch Naming

```
feature/issue-{number}-{short-description}
fix/issue-{number}-{short-description}
docs/issue-{number}-{short-description}
refactor/issue-{number}-{short-description}
```

#### PR Title Format

```
<type>: <description> #<issue-number>
```

**Types**: `feat`, `fix`, `docs`, `refactor`, `test`, `chore`

#### Merge Strategy

- **Student PRs**: Squash and merge to `develop`
- **Release PRs**: Merge commit `develop` → `main`
- **Hotfixes**: Create from `main`, merge back to `main` and `develop`

#### Branch Protection Rules

**`main` branch**:
- Require PR before merging, 2 maintainer approvals, all CI must pass, no force pushes

**`develop` branch**:
- Require PR before merging, 1 maintainer approval, all CI must pass

---

## 🌐 API Contract Summary

### Authentication (Keycloak OIDC — standard endpoints, not custom)

| Flow | Endpoint | Notes |
|------|----------|-------|
| Login | `GET /realms/ai-learning-platform/protocol/openid-connect/auth` | Redirect to Keycloak login page |
| Token | `POST /realms/ai-learning-platform/protocol/openid-connect/token` | Exchange code for JWT |
| Refresh | `POST /realms/ai-learning-platform/protocol/openid-connect/token` | `grant_type=refresh_token` |
| User info | `GET /realms/ai-learning-platform/protocol/openid-connect/userinfo` | Standard OIDC claims |
| JWKS | `GET /realms/ai-learning-platform/protocol/openid-connect/certs` | Used by .NET to validate JWTs |

The frontend uses `next-auth` to handle the OIDC flow; students never call these endpoints directly.

### Student Endpoints (.NET Backend)

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/students/me` | Get current student profile | Yes |
| GET | `/api/students/me/progress` | Get progress summary | Yes |
| GET | `/api/students/me/personality` | Get personality profile | Yes |
| GET | `/api/students/me/skills` | Get skill assessment | Yes |
| GET | `/api/students/me/tasks` | List assigned tasks | Yes |
| GET | `/api/students/me/tasks/{id}` | Get task details | Yes |
| POST | `/api/students/me/tasks/{id}/start` | Mark task as in progress | Yes |
| POST | `/api/students/me/materials/upload` | Upload custom learning material | Yes |
| GET | `/api/students/me/materials` | List uploaded materials | Yes |
| DELETE | `/api/students/me/materials/{id}` | Delete uploaded material | Yes |
| POST | `/api/students/me/personality/assess` | Submit personality assessment | Yes |
| POST | `/api/students/me/ui-interactions` | Log UI interaction | Yes |

### App Generation Endpoints (.NET Backend)

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/apps/generate` | Generate and deploy an app | Yes |
| GET | `/api/apps` | List user's apps | Yes |
| GET | `/api/apps/{name}` | Get app status and URL | Yes |
| POST | `/api/apps/{name}/iterate` | Send follow-up prompt to iterate on app | Yes |
| DELETE | `/api/apps/{name}` | Delete app and its Swarm service | Yes |

### Task Generation Endpoints (.NET Backend)

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/tasks/generate` | Generate task for student | Maintainer |
| POST | `/api/tasks/generate-bulk` | Generate tasks for module | Maintainer |
| POST | `/api/tasks/generate-next` | Auto-generate next task (webhook) | System |

### AI Endpoints (.NET Backend)

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/ai/review-pr` | Trigger AI code review | System (GitHub Actions) |
| POST | `/api/ai/chat` | Student chat with AI | Yes |
| GET | `/api/ai/hint/{taskId}` | Get hint for task | Yes |

### Webhook Endpoints (.NET Backend)

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/webhooks/github` | Receive GitHub events | GitHub signature |

### Deep Agents Sidecar Endpoints (Internal)

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/generate` | Start or resume a build |
| GET | `/status/{app_name}` | Build/run status |
| POST | `/scale/{app_name}` | Set replicas (wake or idle) |
| GET | `/health` | Health check |

### MCP Tool Endpoints (Internal Service-to-Service Only)

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/mcp/tools/create-issue` | Create GitHub issue |
| POST | `/mcp/tools/add-comment` | Post comment on issue/PR |
| POST | `/mcp/tools/get-pr-diff` | Get PR file changes |
| POST | `/mcp/tools/update-labels` | Add/remove issue labels |
| POST | `/mcp/tools/close-issue` | Close GitHub issue |
| GET | `/mcp/health` | Health check |

---

## 🛠️ Tech Stack

### Complete Technology Matrix

| Category | Technology | Version | Purpose |
|----------|-----------|---------|---------|
| **Backend Core** | ASP.NET Core | 8.0 | Web API framework |
| | C# | 12 | Primary language |
| **Identity** | Keycloak | 24.x | OIDC identity provider — login, JWT issuance, user management |
| **MCP Server** | ASP.NET Core | 8.0 | MCP service framework |
| | Octokit.NET | 9.x | GitHub API client |
| **Deep Agents Sidecar** | Python | 3.11 | Sidecar runtime |
| | FastAPI | 0.111.x | Sidecar HTTP layer |
| | LangGraph | 0.2.x | Agent harness (Deep Agents) |
| | docker-py | 7.x | Swarm API client |
| **Frontend** | Next.js | 14 | React framework (App Router) |
| | TypeScript | 5.x | Type-safe JavaScript |
| | React | 18 | UI library |
| | TailwindCSS | 3.x | Utility-first CSS |
| | Monaco Editor | 0.45.x | In-browser code editor |
| | next-auth | 5.x | Keycloak OIDC integration |
| **Database** | PostgreSQL | 16 | Relational DB + checkpoint state + Keycloak DB |
| | EF Core | 10.0 | ORM for .NET |
| **AI & ML** | AI Provider (configurable) | — | Task generation and code review (model-agnostic; default: Gemini 2.5 Flash) |
| | Deep Agents / LangGraph | 0.2.x | App generation tool loop |
| | text-embedding-004 | - | Embedding model |
| **Vector Store** | Qdrant | 1.7.x | Vector database for RAG |
| **GitHub Integration** | Octokit.NET | 9.x | GitHub API client (MCP server) |
| | GitHub App | - | Authentication & webhooks |
| | GitHub Actions | - | CI/CD platform |
| **Compute** | Docker Swarm | 24.x | Container orchestration for generated apps |
| | Docker | 24.x | Image builds |
| **Proxy & TLS** | Traefik | v3.0 | Reverse proxy, auto-discovery, Let's Encrypt |
| **Testing** | xUnit | 2.6.x | .NET unit testing |
| | Testcontainers | 3.7.x | Integration testing |
| | Jest | 29.x | Frontend testing |
| | pytest | 8.x | Python sidecar testing |
| **Observability** | Serilog | 3.x | Structured logging (.NET) |
| **Security** | JWT (RS256) | - | Token-based auth (issued by Keycloak) |
| | HTTPS/TLS | 1.3 | Transport security (managed by Traefik) |

---

## ⚙️ SOLID Principles Enforcement

### Mandatory Rules for All Code

| Principle | Rule | Enforcement |
|-----------|------|-------------|
| **SRP** | Controllers handle HTTP only. Services handle business logic only. Repositories handle data access only. MCP server handles GitHub operations only. Sidecar handles app generation only. | Code review: "Does this class do more than one thing?" — reject if yes. |
| **OCP** | New features added via new implementations of existing interfaces. Never modify existing classes to add behavior. | No changes to existing service classes; only add or extend. |
| **LSP** | All interface implementations honor the full contract. No `NotImplementedException`. | Static analysis bans `NotImplementedException`; code review verifies all methods implemented. |
| **ISP** | No god interfaces. `IDeepAgentsClient`, `IMcpClient`, `IGeminiClient` are separate. | Reject interfaces with >5 methods; require cohesive splits. |
| **DIP** | Application layer has zero references to Infrastructure. All dependencies injected via constructor. MCP server accessed via `IMcpClient`. Sidecar accessed via `IDeepAgentsClient`. | Build-time check: Application.csproj cannot reference Infrastructure.csproj. |

### Code Examples

#### ✅ GOOD: App generation via IDeepAgentsClient

```csharp
// Application layer: depends on abstraction
public class AppGenerationService : IAppGenerationService
{
    private readonly IDeepAgentsClient _deepAgentsClient;
    private readonly IAppRepository _appRepo;

    public AppGenerationService(IDeepAgentsClient deepAgentsClient, IAppRepository appRepo)
    {
        _deepAgentsClient = deepAgentsClient;
        _appRepo = appRepo;
    }

    public async Task<AppDto> GenerateAppAsync(GenerateAppCommand command)
    {
        var app = App.Create(command.UserId, command.Prompt, command.AppType);
        await _appRepo.AddAsync(app);

        var result = await _deepAgentsClient.GenerateAsync(app.Name, command.Prompt, command.AppType);

        app.MarkDeployed(result.Url);
        await _appRepo.UpdateAsync(app);

        return AppDto.From(app);
    }
}

// Infrastructure: implements the abstraction (calls sidecar over HTTP)
public class DeepAgentsClient : IDeepAgentsClient
{
    private readonly HttpClient _httpClient;

    public async Task<GenerateResult> GenerateAsync(string appName, string prompt, string appType)
    {
        var response = await _httpClient.PostAsJsonAsync("/generate",
            new { app_name = appName, prompt, app_type = appType });
        return await response.Content.ReadFromJsonAsync<GenerateResult>();
    }
}
```

#### ❌ BAD: Sidecar logic in the controller

```csharp
// ❌ Controller calling docker directly instead of going through the service layer
[HttpPost("apps/generate")]
public async Task<IActionResult> Generate(GenerateAppRequest request)
{
    var client = new DockerClient(); // ❌ infrastructure in controller
    client.Services.Create(...);    // ❌ business logic in controller
    return Ok();
}
```

---

## 🔒 Security Model

### Security Layers

#### 1. Authentication & Authorization (Keycloak)

- **OIDC flow**: Authorization Code + PKCE; no implicit flow, no resource owner password grant
- **Token type**: RS256-signed JWTs; .NET backend validates via Keycloak's JWKS endpoint — no shared secret, no calls to Keycloak on every request
- **Token claims**: `sub` (Keycloak user ID), `email`, `realm_access.roles` (student/maintainer), `github_username` (custom claim via protocol mapper)
- **Token storage**: `next-auth` stores tokens server-side in an encrypted session cookie — access tokens never written to `localStorage`
- **Role enforcement**: `[Authorize(Roles = "maintainer")]` on protected endpoints; ASP.NET Core JWT middleware maps Keycloak realm roles automatically
- **Session revocation**: Keycloak admin API can revoke sessions; refresh tokens honor the revocation on next use

#### 2. GitHub App Security

- **App Token vs PAT**: Uses GitHub App installation token (scoped, revocable)
- **Token Storage**: Environment variable `GITHUB_APP_PRIVATE_KEY` in **MCP server only**
- **Webhook Validation**: GitHub signature verification via `HMAC-SHA256`

#### 3. MCP Server Security

- **Internal Service Only**: Not publicly routable; behind Traefik with no public label
- **Service-to-Service Auth**: Shared secret in `X-Service-Token` header
- **Audit Logging**: All GitHub operations logged with trace ID

#### 4. Deep Agents Sidecar Security

- **Internal Service Only**: Not publicly routable; no Traefik label
- **Workspace Jailing**: Filesystem backend scoped to `/app/workspace/user-generated/{appName}` — agent tools cannot traverse outside it
- **Resource Limits in Code**: CPU/memory caps set in `docker_run_tool` and the Swarm service spec, not in the prompt
- **Placement Constraints**: Build workloads constrained to `node.labels.role==build-worker` — generated apps never land on the traffic node
- **No Docker Socket Mount**: Sidecar talks to the Swarm manager API over TCP/TLS, not via a mounted `/var/run/docker.sock`
- **`interrupt_on` by `app_type`**: Sandbox apps pause before every shell execution; project apps pause before edits to an already-deployed app

#### 5. Traefik Security

- **Single Docker socket mount**: Traefik alone mounts `/var/run/docker.sock:ro` on the manager node for service-label discovery — no other service does this
- **TLS everywhere**: All public routes go through Traefik's Let's Encrypt resolver; HTTP is redirected to HTTPS
- **Internal routes unlabelled**: MCP server, Deep Agents sidecar, and the Traefik dashboard (without auth middleware) have no `traefik.enable=true` label — they are not publicly routable

#### 6. AI Security

- **Zero Secret Exposure**: Neither Gemini nor Deep Agents receive API keys, tokens, or connection strings
- **Prompt Injection Defense**: User input sanitized before sending to either AI system
- **Rate Limiting**: Per-user limits on both task generation and app generation endpoints
- **Audit Logging**: Every AI tool call logged with trace ID, input/output

#### 7. Database Security

- **Connection Strings**: Environment variables, never in code
- **Parameterized Queries**: EF Core prevents SQL injection
- **Least Privilege**: DB user has only required permissions
- **Keycloak DB isolated**: Keycloak uses its own database instance (`keycloak` DB); the platform's main DB user has no access to it

### Threat Model

| Threat | Mitigation |
|--------|------------|
| **XSS Attack** | `next-auth` server-side sessions; no tokens in `localStorage` |
| **CSRF Attack** | SameSite cookies; CSRF tokens on state-changing endpoints |
| **SQL Injection** | Parameterized queries via EF Core |
| **Prompt Injection** | Sanitize input before AI, validate tool call responses |
| **Workspace Escape** | Filesystem backend jailed per app; sidecar cannot traverse outside |
| **Resource Exhaustion** | Swarm resource limits in code + concurrency semaphore on sidecar |
| **Docker Socket Abuse** | Only Traefik mounts the socket (read-only); sidecar uses Swarm TCP/TLS only |
| **Token Theft** | Short-lived JWTs; server-side session storage; Keycloak revocation |
| **Unauthorized GitHub Access** | GitHub App token isolated in MCP server |
| **MCP Server Compromise** | Internal network only; no Traefik label; service auth required |
| **DoS via AI Abuse** | Rate limiting + build queue cap on sidecar |
| **Expired SSL certs** | Traefik auto-renews Let's Encrypt certs before expiry |

---

## 🤝 Contributing Guide Summary

### Getting Started

1. **Claim an issue**: Comment on an open issue
2. **Create branch**: `git checkout -b feature/issue-{number}-{description}`
3. **Write code + tests**: Follow SOLID principles, add unit tests
4. **Commit**: `feat: add repository pattern #42`
5. **Open PR** and wait for CI and AI review
6. **Address feedback**, get maintainer approval
7. **Merge**: Squash to `develop`; AI assigns next task within 2 minutes

### Code Standards

- **Languages**: C# 14 (backend/MCP), TypeScript (frontend), Python 3.11 (sidecar)
- **Tests**: Every new feature requires unit tests (minimum 80% coverage)
- **SOLID**: Strictly enforced
- **MCP Integration**: Never call GitHub API directly; always use `IMcpClient`
- **App Generation**: Never call Docker/Swarm directly from .NET; always use `IDeepAgentsClient`
- **Auth**: Never implement custom token issuance or validation logic — use Keycloak OIDC and the ASP.NET Core JWT middleware

### What to Avoid

- Large PRs (>400 lines) — split into smaller PRs
- Unrelated changes — one PR per issue
- Missing tests — no PR without tests for new code
- Direct GitHub API calls — always use MCP client
- Direct Swarm/Docker calls from .NET — always use `IDeepAgentsClient`
- Mounted Docker socket (`/var/run/docker.sock`) — Traefik already holds it; the sidecar uses Swarm TCP/TLS
- Custom JWT issuance or parsing — Keycloak handles this; the .NET backend only validates

---

## 🤖 Model-Agnostic AI & Bring Your Own Keys (BYOK)

The platform is designed to work with any LLM provider — you are never locked to a single vendor.

### How it works

| Layer | Default | How to swap |
|---|---|---|
| Task generation (backend) | Gemini 2.5 Flash | Set `AI_PROVIDER` + `AI_API_KEY` in backend env |
| App generation (sidecar) | Anthropic Claude | Set `DEEP_AGENTS_MODEL` in sidecar env |
| Code review (CI) | Gemini via GitHub Action | Swap the action or provider env var |

The backend uses an `IAiClient` abstraction over the task-generation AI. Concrete implementations for Gemini, OpenAI, Anthropic, and any OpenAI-compatible endpoint ship in `Infrastructure/AI/`. Switching providers requires only an env var change — no code changes.

### BYOK (Bring Your Own Keys)

Users of the platform can optionally supply their own AI provider API keys instead of using the platform's shared quota. This is a hybrid model:

- **Shared mode (default)**: The platform's configured API key is used; usage is metered against the user's quota.
- **BYOK mode**: The user supplies their own API key via their profile settings. The key is stored encrypted (AES-256) in the database and decrypted only at request time — never logged or exposed.

BYOK is enforced at the application layer: the `IStudentContextService` resolves which key to use before passing it to `IAiClient`. The user's key is never forwarded to the MCP server or GitHub.

```bash
# User-level BYOK key (stored encrypted in DB, resolved at runtime)
# Users set this via their profile UI — not in .env
AI_ENCRYPTION_KEY=base64-encoded-256-bit-key   # Platform-level key used to encrypt user BYOK keys
```

---

## 🌍 Environment Variables Reference

### .NET Backend (`src/backend/Api/.env`)

```bash
# AI Provider for task generation (model-agnostic — swap provider here)
AI_PROVIDER=gemini                         # gemini | openai | anthropic | openai-compatible
AI_API_KEY=your-provider-api-key
AI_MODEL=gemini-2.5-flash                  # model name for the chosen provider
AI_BASE_URL=                               # required for openai-compatible providers only

# BYOK encryption
AI_ENCRYPTION_KEY=base64-encoded-256-bit-key

# MCP Server Connection
MCP_SERVER_URL=http://localhost:5001
SERVICE_AUTH_TOKEN=shared-secret-with-mcp-server

# Deep Agents Sidecar Connection
DEEP_AGENTS_SIDECAR_URL=http://localhost:8001
SIDECAR_AUTH_TOKEN=shared-secret-with-sidecar

# Database
DB_CONNECTION_STRING=Host=localhost;Port=5432;Database=ailearning;Username=postgres;Password=yourpassword

# Vector Store (Qdrant)
VECTOR_STORE_URL=http://localhost:6333
VECTOR_STORE_API_KEY=optional-api-key

# Keycloak OIDC validation
KEYCLOAK_AUTHORITY=https://auth.yourdomain.com/realms/ai-learning-platform
KEYCLOAK_AUDIENCE=dotnet-backend

# Rate Limiting
RATE_LIMIT_STUDENT_TASKS=10       # task gen requests per minute
RATE_LIMIT_STUDENT_APPS=5         # app gen requests per minute
RATE_LIMIT_MAINTAINER=100

# Logging
LOG_LEVEL=Information
SERILOG_MINIMUM_LEVEL=Information
```

### Keycloak (`keycloak/.env`)

```bash
# Database
KC_DB=postgres
KC_DB_URL=jdbc:postgresql://localhost:5432/keycloak
KC_DB_USERNAME=keycloak_user
KC_DB_PASSWORD=yourpassword

# Admin credentials (change immediately after first boot)
KEYCLOAK_ADMIN=admin
KEYCLOAK_ADMIN_PASSWORD=change-me-in-production

# Hostname (Traefik terminates TLS; Keycloak sees HTTP internally)
KC_HOSTNAME=auth.yourdomain.com
KC_HTTP_ENABLED=true
KC_PROXY=edge

# Realm import (pre-configured realm JSON checked into repo)
KC_IMPORT=/opt/keycloak/data/import/ai-learning-platform-realm.json
```

### Deep Agents Sidecar (`sidecar/.env`)

```bash
# AI Model (model-agnostic — swap provider here, no code changes)
DEEP_AGENTS_MODEL=anthropic:claude-sonnet-4-6
ANTHROPIC_API_KEY=sk-ant-XXXXXXXXXXXX

# Docker Swarm Manager
SWARM_MANAGER_URL=tcp://<MANAGER_IP>:2377
SWARM_TLS_CA=/certs/ca.pem
SWARM_TLS_CERT=/certs/cert.pem
SWARM_TLS_KEY=/certs/key.pem

# App subdomain base
APP_BASE_DOMAIN=yourdomain.com

# Workspace
WORKSPACE_ROOT=/app/workspace/user-generated

# Postgres (checkpoint state)
POSTGRES_URL=postgresql://postgres:yourpassword@localhost:5432/ailearning

# Service auth (validates requests from .NET backend)
SIDECAR_AUTH_TOKEN=shared-secret-with-sidecar

# Concurrency cap (max parallel builds)
MAX_CONCURRENT_BUILDS=5

# Server
SIDECAR_PORT=8001
```

### MCP Server (`src/mcp/.env`)

```bash
GITHUB_APP_ID=123456
GITHUB_APP_PRIVATE_KEY=-----BEGIN RSA PRIVATE KEY-----\nMIIE...
GITHUB_APP_INSTALLATION_ID=78901234
GITHUB_REPO_OWNER=your-org
GITHUB_REPO_NAME=ai-learning-platform
SERVICE_AUTH_TOKEN=shared-secret-with-dotnet-backend
MCP_PORT=5001
MCP_BIND_ADDRESS=127.0.0.1
DB_CONNECTION_STRING=Host=localhost;Port=5432;Database=ailearning;Username=postgres;Password=yourpassword
RATE_LIMIT_PER_SERVICE=100
LOG_LEVEL=Information
```

### Next.js Frontend (`src/frontend/.env.local`)

```bash
NEXT_PUBLIC_API_URL=https://yourdomain.com
NEXT_PUBLIC_APP_BASE_DOMAIN=yourdomain.com
NEXT_PUBLIC_GITHUB_REPO=https://github.com/Open-IN/OIN
NEXT_PUBLIC_ENABLE_MONACO_EDITOR=true
NEXT_PUBLIC_ENABLE_AI_CHAT=true
NEXT_PUBLIC_ENABLE_APP_GENERATION=true

# next-auth Keycloak provider (server-side only — not NEXT_PUBLIC_)
AUTH_KEYCLOAK_ID=nextjs-frontend
AUTH_KEYCLOAK_SECRET=client-secret-from-keycloak
AUTH_KEYCLOAK_ISSUER=https://auth.yourdomain.com/realms/ai-learning-platform
NEXTAUTH_SECRET=random-32-char-string
NEXTAUTH_URL=https://yourdomain.com
```

### Docker Compose (`.env` in root)

```bash
# PostgreSQL (shared)
POSTGRES_USER=postgres
POSTGRES_PASSWORD=yourpassword
POSTGRES_DB=ailearning

# Keycloak DB
KEYCLOAK_DB_USER=keycloak_user
KEYCLOAK_DB_PASSWORD=yourpassword

# Qdrant
QDRANT_API_KEY=optional-key-for-production

# Traefik
TRAEFIK_ACME_EMAIL=admin@yourdomain.com
TRAEFIK_DOMAIN=yourdomain.com

# Ports (internal — Traefik handles external 80/443)
DOTNET_PORT=5000
MCP_PORT=5001
SIDECAR_PORT=8001
KEYCLOAK_PORT=8080
POSTGRES_PORT=5432
QDRANT_PORT=6333

# Service auth
SERVICE_AUTH_TOKEN=shared-secret-between-services
```

### GitHub Actions Secrets

| Secret Name | Description |
|-------------|-------------|
| `API_URL` | .NET backend URL (production) |
| `MCP_SERVER_URL` | MCP server URL (internal only) |
| `SERVICE_AUTH_TOKEN` | Service-to-service authentication token |
| `GEMINI_API_KEY` | Google Gemini API key |
| `GITHUB_TOKEN` | Auto-provided by GitHub Actions |
| `DOCKER_USERNAME` | Docker Hub username |
| `DOCKER_PASSWORD` | Docker Hub token |

---

## 📁 Project Structure

```
ai-learning-platform/
├── .github/
│   ├── workflows/
│   │   ├── dotnet-backend.yml
│   │   ├── mcp-server.yml
│   │   ├── frontend.yml
│   │   ├── sidecar.yml                   # Deep Agents sidecar CI
│   │   ├── ai-code-review.yml
│   │   └── next-task-assignment.yml
│   └── PULL_REQUEST_TEMPLATE.md
├── keycloak/
│   └── realms/
│       └── ai-learning-platform-realm.json  # Realm config (clients, roles, mappers)
├── traefik/
│   └── traefik.yml                        # Static config: entrypoints, providers, ACME
├── sidecar/                               # Deep Agents Python service
│   ├── main.py                            # FastAPI entrypoint
│   ├── agent.py                           # LangGraph graph + tools
│   ├── tools/
│   │   ├── docker_tools.py               # docker_build / docker_run / docker_stop
│   │   └── quota_tools.py                # check_user_quota, record_build
│   ├── tests/
│   └── requirements.txt
├── swarm/
│   ├── stack.yml                          # Swarm stack definition
│   └── join-tokens.md                    # (gitignored) manager/worker tokens
├── src/
│   ├── backend/                           # .NET Web API (Clean Architecture)
│   │   ├── Api/
│   │   │   ├── Controllers/
│   │   │   │   ├── StudentsController.cs
│   │   │   │   ├── TasksController.cs
│   │   │   │   ├── AppsController.cs     # App generation endpoints
│   │   │   │   ├── AiController.cs
│   │   │   │   └── WebhooksController.cs
│   │   │   ├── Middleware/
│   │   │   ├── Program.cs                # Keycloak JWT validation wired here
│   │   │   └── DependencyInjection.cs
│   │   ├── Application/
│   │   │   ├── Common/Interfaces/
│   │   │   │   ├── IGeminiClient.cs
│   │   │   │   ├── IMcpClient.cs
│   │   │   │   ├── IDeepAgentsClient.cs  # Sidecar abstraction
│   │   │   │   └── IVectorStoreService.cs
│   │   │   ├── Students/
│   │   │   ├── Tasks/
│   │   │   └── Apps/
│   │   │       ├── IAppGenerationService.cs
│   │   │       └── AppGenerationService.cs
│   │   ├── Domain/
│   │   │   ├── Entities/
│   │   │   │   ├── Student.cs            # keycloak_user_id instead of local credentials
│   │   │   │   ├── Module.cs
│   │   │   │   ├── Task.cs
│   │   │   │   ├── App.cs               # app_type, expires_at, last_active_at
│   │   │   │   └── ProgressRecord.cs
│   │   │   └── Events/
│   │   │       ├── TaskCompletedEvent.cs
│   │   │       ├── AppDeployedEvent.cs
│   │   │       └── AppScaledToZeroEvent.cs
│   │   └── Infrastructure/
│   │       ├── Persistence/
│   │       ├── AI/
│   │       │   └── GeminiClient.cs
│   │       ├── Mcp/
│   │       │   └── McpClient.cs
│   │       ├── Sidecar/
│   │       │   └── DeepAgentsClient.cs  # HTTP client for sidecar
│   │       └── VectorStore/
│   ├── mcp/                               # MCP Server (GitHub ops)
│   └── frontend/                          # Next.js App
│       └── app/
│           ├── api/auth/[...nextauth]/    # next-auth Keycloak handler
│           ├── apps/
│           │   ├── page.tsx              # User's apps list
│           │   ├── new/page.tsx          # App generation prompt
│           │   └── [appName]/page.tsx    # Project app iteration
│           ├── dashboard/page.tsx
│           ├── tasks/page.tsx
│           └── ...
├── apps/
│   └── user-generated/                   # Deep Agents' workspace root (jailed per-app)
├── tests/
│   ├── backend/
│   └── mcp/
├── docker-compose.yml                    # Traffic-node services: .NET API, Traefik, Keycloak, Sidecar
├── docker-compose.dev.yml
├── .gitignore
├── .editorconfig
└── README.md
```

---

## 📊 Summary

This platform serves two complementary modes on one shared infrastructure stack:

**Edtech mode** — students learn by building real software. AI generates tasks as GitHub issues, CI validates their work, AI reviews their PRs, and the learning loop continues autonomously.

**Builder mode** — users describe what they want and Deep Agents generates, deploys, and iterates on real apps hosted on Docker Swarm. Sandbox apps are short-lived exercises; project apps persist, scale to zero on idle, and wake on demand.

### Key Architectural Decisions

| Decision | Rationale |
|----------|-----------|
| **`app_type` flag, not separate systems** | One Swarm, one Postgres, one sidecar — ops simplicity with differentiated user experience |
| **Deep Agents over OpenCode CLI** | In-process tool loop, programmatic control, model-agnostic, no subprocess per request |
| **Docker Swarm over raw socket mount** | API never holds host-root-equivalent access; scale-out is `docker swarm join` with no code changes |
| **Single VPS as Swarm of one** | Behaves identically at one node as at ten; no re-architecture when scaling |
| **Postgres as checkpoint store** | Multiple sidecar instances can resume any in-flight build; no single-process state |
| **Keycloak over custom auth** | Zero custom auth code — registration, login, JWT issuance, refresh, revocation are all pre-built; reduces attack surface |
| **Traefik over Nginx** | Auto-discovers Swarm services via labels — no config reload when Deep Agents deploys a new app; built-in Let's Encrypt for wildcard TLS |
| **MCP Server Separation** | GitHub operations isolated for security; Gemini never holds tokens |
| **Gemini for task gen, Deep Agents for app gen** | Each AI system used where it fits; swappable model provider in sidecar via env var |

### Open Questions

1. **Base domain** for wildcard subdomain configuration?
2. **Model provider** for Deep Agents — Anthropic only, or a mix (cheaper model for simple sandbox apps, stronger model for complex project apps)?
3. **Scale-out trigger** — sustained build queue depth, host CPU/memory thresholds, or a manual call once real usage patterns are visible?
4. **Postgres hosting** — self-hosted on the traffic node, or a managed instance? Given it now holds Keycloak data and Deep Agents checkpoint state, durability matters more than before.
5. **Idle thresholds** — is 30 minutes the right scale-to-zero window for project apps? What sandbox TTL makes sense per lesson type?
6. **Traefik DNS challenge provider** — Cloudflare, Route 53, DigitalOcean, or other? Determines which DNS API credentials to configure for wildcard cert issuance.

---

*Last updated: 2026-07-12*
