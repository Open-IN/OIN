# DevOps Resources

Setup guides and references for contributors to `swarm/`, `traefik/`, `keycloak/`, and `.github/workflows/`.

---

## Local Setup

### Prerequisites

```bash
docker --version         # must be 24+
docker compose version   # must be 2.x (ships with Docker Desktop)
docker swarm init        # initialise a single-node swarm for local testing
```

### Start the core stack

```bash
# Start Postgres, Keycloak, and Qdrant (development overrides)
docker compose -f docker-compose.dev.yml up -d

# Verify all containers are healthy
docker compose ps
```

### Keycloak admin console

Once the stack is running: `http://localhost:8080`
- Default admin: `admin` / `change-me-in-production` (see `keycloak/.env.example`)
- Realm: `ai-learning-platform`
- Pre-configured clients: `nextjs-frontend` (public, PKCE), `dotnet-backend` (bearer-only)

---

## Docker Swarm

### Key concepts

- **Manager node**: Schedules services, holds the Swarm control plane. Runs Traefik and the core platform services.
- **Build-worker node**: Runs user-generated app containers, constrained via Swarm node labels.
- **Overlay network**: Cross-node communication. All platform services share one; generated apps get isolated networks.

### Useful commands

```bash
# View running services
docker service ls

# View logs for a service
docker service logs platform_backend --follow

# Scale a service
docker service scale platform_backend=2

# Deploy or update the stack
docker stack deploy -c swarm/stack.yml platform

# Drain a node before maintenance
docker node update --availability drain <node-id>
```

### Node labelling (constrain generated apps)

```bash
# Label the build worker so generated containers land there
docker node update --label-add role=build-worker <worker-node-id>
```

Services in `swarm/stack.yml` use `constraints: [node.labels.role == build-worker]` to enforce this.

---

## Traefik

### How it works

- Traefik watches the Swarm API for service changes via the Docker provider
- Services become routable by adding labels — no config file reload needed
- TLS is automated via Let's Encrypt with DNS challenge (Cloudflare by default)

### Key files

- `traefik/traefik.yml` — static config: entrypoints, providers, certificate resolvers
- Labels on services in `docker-compose.yml` / `swarm/stack.yml` — dynamic routing rules

### Common label patterns

```yaml
labels:
  - "traefik.enable=true"
  - "traefik.http.routers.myservice.rule=Host(`myservice.yourdomain.com`)"
  - "traefik.http.routers.myservice.entrypoints=websecure"
  - "traefik.http.routers.myservice.tls.certresolver=letsencrypt"
  - "traefik.http.services.myservice.loadbalancer.server.port=5000"
```

- [Traefik v3 docs](https://doc.traefik.io/traefik/) — full reference
- [Docker provider](https://doc.traefik.io/traefik/providers/docker/) — how Swarm service labels work

---

## Keycloak

### Realm management

The realm configuration is stored in `keycloak/realms/ai-learning-platform-realm.json`. Changes must be:
1. Made in the Keycloak admin console
2. Exported: `Admin Console → Realm Settings → Export`
3. Committed to `keycloak/realms/` so they're reproducible

Never make realm changes that aren't tracked in git.

### Key references

- [Keycloak 24 docs](https://www.keycloak.org/documentation) — realm configuration, clients, roles
- [PKCE flow](https://www.keycloak.org/docs/latest/securing_apps/#_javascript_adapter) — used by the Next.js frontend
- [Protocol mappers](https://www.keycloak.org/docs/latest/server_admin/#_protocol-mappers) — how `github_username` gets into the JWT

---

## GitHub Actions

### Workflows

| File | Trigger | What it does |
|---|---|---|
| `dotnet-backend.yml` | Push / PR to `src/backend/**` | .NET 10 build + test |
| `frontend.yml` | Push / PR to `src/frontend/**` | TypeScript check + Jest + Next.js build |
| `mcp-server.yml` | Push / PR to `src/mcp/**` | .NET 10 build + test |
| `sidecar.yml` | Push / PR to `sidecar/**` | pip install + pytest |
| `web.yml` | Push / PR to `src/web/**` | Next.js build |
| `ai-code-review.yml` | PR opened/updated | AI code review via configured provider |
| `next-task-assignment.yml` | PR merged | Generate next learning task for student |

### Useful references

- [GitHub Actions docs](https://docs.github.com/en/actions) — workflow syntax, secrets, environments
- [actions/setup-dotnet](https://github.com/actions/setup-dotnet) — .NET SDK setup action
- [actions/setup-node](https://github.com/actions/setup-node) — Node.js setup action
- [docker/build-push-action](https://github.com/docker/build-push-action) — build and push Docker images

---

## Useful Tools

- [Portainer](https://www.portainer.io/) — web UI for Docker Swarm management (optional, not in the stack by default)
- [lazydocker](https://github.com/jesseduffield/lazydocker) — terminal UI for Docker
- [act](https://github.com/nektos/act) — run GitHub Actions locally before pushing
- [ctop](https://github.com/bcicen/ctop) — `top`-like interface for containers
