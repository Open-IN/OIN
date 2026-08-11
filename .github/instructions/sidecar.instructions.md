---
applyTo: "sidecar/**"
---

# OIN Sidecar Instructions

## Stack
Python 3.11 · FastAPI · LangGraph (Deep Agents) · docker-py · psycopg3

## Purpose
The sidecar is the only service that talks to Docker Swarm. It receives build requests from the .NET backend over HTTP, runs the Deep Agents tool loop to generate and deploy apps, and writes checkpoint state to Postgres.

## Key rules
- All Docker/Swarm operations go through `docker_build_tool`, `docker_run_tool`, `docker_stop_tool` in `tools/docker_tools.py`. Never call `docker.DockerClient` from `main.py` directly (except in endpoint helpers for status/scale).
- Always call `check_user_quota` before starting a build and `record_build` when it completes.
- Workspace paths are jailed to `$WORKSPACE_ROOT/{app_name}` — never traverse outside.
- Resource limits (CPU 0.5, RAM 256MB) are set in `docker_run_tool` — never rely on the prompt to enforce limits.
- `interrupt_on` policy must branch on `app_type`: `sandbox` → pause before every shell execute; `project` → pause before edits to already-deployed apps.

## Agent construction
Use `create_deep_agent` from the `deepagents` package. The model is configured via `DEEP_AGENTS_MODEL` env var — never hardcode a model name.

## Checkpoint state
Use `AsyncPostgresSaver` from `langgraph-checkpoint-postgres`. State lives in Postgres so multiple sidecar instances can resume any in-flight build.

## Concurrency
A semaphore (`asyncio.Semaphore(MAX_CONCURRENT_BUILDS)`) gates all `/generate` requests. Respect it — do not remove it.

## Auth
All endpoints except `/health` require `X-Service-Token` header matching `SIDECAR_AUTH_TOKEN` env var.
