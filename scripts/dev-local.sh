#!/usr/bin/env bash
# Run services natively (hot reload). Needs: .NET 9 SDK, Node 22, Python 3.12, and Postgres from Docker.
set -euo pipefail
cd "$(dirname "$0")/.."
docker compose -f infrastructure/docker-compose.yml --env-file .env up -d postgres
echo "Now run these in three terminals:"
echo "  1) cd ai-service && python -m venv .venv && source .venv/bin/activate && pip install -r requirements.txt && AI_API_KEY=dev-ai-key uvicorn app.main:app --reload --port 8000"
echo "  2) cd backend/src/UkweliCheck.API && dotnet run --launch-profile http"
echo "  3) cd frontend/ukweli-check-ui && npm install && npm start"
