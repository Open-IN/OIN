# DevOps Learning Track

**Codebase areas**: `swarm/` · `traefik/` · `keycloak/` · `.github/workflows/` · `docker-compose.yml`

**Stack**: Docker Swarm · Traefik v3 · Keycloak 24 · GitHub Actions · PostgreSQL 16

---

## Prerequisites

- Basic Linux command line (file navigation, process management, environment variables)
- Familiarity with Docker containers (what they are, `docker run`, `docker ps`)
- No Swarm or Traefik experience required at beginner level

Resources to fill gaps: [resources/devops/README.md](../../resources/devops/README.md)

---

## Architecture Overview

```
Internet → Traefik (TLS termination, routing) → Platform services
                                               → Generated app containers

Docker Swarm:
  Manager node (runs Traefik, core services)
  Build-worker node (runs generated app containers)

Identity:
  Keycloak ← PostgreSQL (separate DB)
  All services validate JWTs issued by Keycloak

CI/CD (GitHub Actions):
  Per-service workflows: build → test → (deploy on merge to main)
```

The deployment model is intentionally minimal: a single VPS can run the entire stack as a Swarm of one. New nodes join with `docker swarm join` and Traefik auto-discovers them — no config reload.

---

## Beginner

**Goal**: Understand the containerisation layer and make a scoped change to CI or Compose config.

**Typical issues**:
- Add a health check to a service in `docker-compose.yml`
- Fix a broken GitHub Actions step (e.g. wrong Node or .NET version)
- Add a missing environment variable to `.env.example`
- Document the local development setup for one service

**Files to explore first**:
- `docker-compose.dev.yml` — development stack (Postgres, Keycloak, Qdrant)
- `.github/workflows/dotnet-backend.yml` — .NET 10 CI pipeline
- `.github/workflows/frontend.yml` — Next.js CI pipeline
- `traefik/traefik.yml` — static Traefik config (entrypoints, providers, TLS)

**Key things to understand first**:
- Why Traefik holds the Docker socket (`/var/run/docker.sock`) and the sidecar does not
- How Docker labels on services become Traefik routing rules
- How `docker-compose.dev.yml` overrides `docker-compose.yml` for local development

**Checklist before your first PR**:
- [ ] Changed workflow runs successfully (check Actions tab on your fork)
- [ ] Compose changes tested locally with `docker compose up --build`
- [ ] No secrets committed — use `.env.example` to document new variables, not actual values

---

## Intermediate

**Goal**: Extend the CI pipeline, configure Swarm constraints, or harden the Keycloak setup.

**Typical issues**:
- Add a Docker image build and push step to the sidecar CI workflow
- Configure Swarm node labels to constrain generated apps to build-worker nodes only
- Add a dependency between services in `docker-compose.yml` using `depends_on` with health checks
- Set up Keycloak realm export automation (so realm changes are tracked in git)
- Add staging environment support to a workflow (deploy to staging on PR merge, prod on release)

**Concepts to understand**:
- Swarm service constraints: `node.labels.role == build-worker` prevents user-generated containers from landing on the manager
- Traefik dynamic config via Docker labels: `traefik.http.routers.<name>.rule=Host(...)`
- Keycloak PKCE flow: why `nextjs-frontend` client is public (no client secret) while `dotnet-backend` is bearer-only
- GitHub Actions secrets vs. environment variables — where each belongs

**Checklist**:
- [ ] Swarm config changes tested on a local multi-node setup (two VMs or Docker-in-Docker)
- [ ] Keycloak realm changes exported to `keycloak/realms/` so they're reproducible
- [ ] New CI workflow step does not add more than 2 minutes to the pipeline

---

## Advanced

**Goal**: Design production hardening, disaster recovery, and observability across the full stack.

**Typical issues**:
- Implement TLS mutual authentication between the .NET backend and the MCP server
- Set up Swarm node drain and rebalance without downtime for running generated apps
- Add structured log shipping from all services to a centralised store (e.g. Loki)
- Implement automated Postgres backups with point-in-time recovery
- Set up a canary deployment strategy for the core platform services
- Add rate limiting at the Traefik layer (middleware plugin) as a complement to application-level limits

**Security checklist for Swarm**:
- All inter-node communication uses Swarm's built-in mutual TLS
- The Swarm manager API is not publicly routable — sidecar connects via internal overlay network
- Generated app containers run without elevated privileges (`--cap-drop ALL`)
- Resource limits (CPU and memory) are enforced on every service in `swarm/stack.yml`

**Expectations at this level**:
- You can explain the full TLS chain: Let's Encrypt → Traefik → service → Keycloak → JWT
- You write runbooks, not just code — operational changes come with a recovery procedure
- You review DevOps PRs and flag any changes that could affect running generated apps

---

## Label

All DevOps issues are labelled `devops`. Filter: [`is:open label:devops`](https://github.com/Open-IN/OIN/issues?q=is%3Aopen+label%3Adevops)
