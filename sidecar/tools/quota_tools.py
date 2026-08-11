import os

import psycopg
from langchain_core.tools import tool


def _conn_string() -> str:
    return os.environ["POSTGRES_URL"]


@tool
def check_user_quota(user_id: str) -> dict:
    """Check whether the user has remaining build quota. Call before starting any build."""
    with psycopg.connect(_conn_string()) as conn:
        row = conn.execute(
            "SELECT COUNT(*) FROM apps WHERE user_id = %s AND status IN ('building', 'running')",
            (user_id,),
        ).fetchone()
    active_builds = row[0] if row else 0
    limit = int(os.getenv("MAX_APPS_PER_USER", "10"))
    return {"user_id": user_id, "active_builds": active_builds, "limit": limit, "allowed": active_builds < limit}


@tool
def record_build(app_name: str, user_id: str, app_type: str, status: str) -> str:
    """Upsert the app record in Postgres after a build completes or fails."""
    with psycopg.connect(_conn_string()) as conn:
        conn.execute(
            """
            INSERT INTO apps (name, user_id, app_type, status, last_active_at, created_at, updated_at)
            VALUES (%s, %s, %s, %s, now(), now(), now())
            ON CONFLICT (name) DO UPDATE
              SET status = EXCLUDED.status,
                  last_active_at = now(),
                  updated_at = now()
            """,
            (app_name, user_id, app_type, status),
        )
        conn.commit()
    return f"App {app_name} recorded with status={status}"
