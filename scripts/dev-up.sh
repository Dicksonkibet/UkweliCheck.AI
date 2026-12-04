#!/usr/bin/env bash
# Start the full stack in Docker. Usage: scripts/dev-up.sh [--profile full]
set -euo pipefail
cd "$(dirname "$0")/.."
[ -f .env ] || { cp .env.example .env; echo "Created .env from .env.example. Edit the secrets, then re-run."; exit 1; }
docker compose -f infrastructure/docker-compose.yml --env-file .env "$@" up --build
