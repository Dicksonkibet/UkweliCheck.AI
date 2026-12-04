# Setup guide

Two ways to run the stub. Pick one.

## Prerequisites

| Tool | Version | Needed for |
|---|---|---|
| Git | any | everything |
| Docker + Compose v2 | recent | Option A, and Postgres in Option B |
| .NET SDK | 9.0 | Option B |
| Node.js | 22 LTS | Option B |
| Python | 3.12 | Option B |

## Option A: everything in Docker (simplest)

```bash
cp .env.example .env          # then edit the secrets in .env
scripts/dev-up.sh             # builds and starts postgres, ai-service, api, frontend
```

| Service | URL |
|---|---|
| Web app | http://localhost:4200 |
| API + Swagger | http://localhost:5000/swagger |
| AI service docs | http://localhost:8000/docs |

Optional extras (OpenSearch and MinIO, not used by the stub yet):

```bash
scripts/dev-up.sh --profile full
```

Stop with `Ctrl+C`; remove containers with
`docker compose -f infrastructure/docker-compose.yml down` (add `-v` to also delete data).

## Option B: native processes with hot reload

```bash
cp .env.example .env
docker compose -f infrastructure/docker-compose.yml --env-file .env up -d postgres
```

Terminal 1, AI service:

```bash
cd ai-service
python -m venv .venv && source .venv/bin/activate
pip install -r requirements.txt
AI_API_KEY=dev-ai-key uvicorn app.main:app --reload --port 8000
```

Terminal 2, API (the `http` launch profile sets dev-only secrets and a seeded admin):

```bash
cd backend/src/UkweliCheck.API
dotnet run --launch-profile http
```

Terminal 3, frontend (`ng serve` proxies `/api` to `localhost:5000`):

```bash
cd frontend/ukweli-check-ui
npm install
npm start
```

> The launch profile's Postgres password must match `POSTGRES_PASSWORD` in `.env`.
> `appsettings.json` defaults to `change-me-postgres`, the same as `.env.example`.

## Verify it works (5-minute checklist)

1. Open http://localhost:4200. The **System status** panel should show *API: ok* and *AI service: ok*.
2. Open the Swagger page. `GET /api/v1/system/status` returns `api: ok`.
3. Sign in at http://localhost:4200/login with the seeded admin
   (`admin@ukwelicheck.local` / the `SEED_ADMIN_PASSWORD` you set; Option B default is `ChangeMe!12345`).
4. In the staff workspace, add a claim. It appears in the list and gets a detected language.
5. Register a normal user via `POST /api/v1/auth/register` and sign in. `GET /api/v1/claims` should return **403**
   because the PublicUser role has no `Claims.View` permission. That proves server-side permission checks.

## Database migrations

The stub creates tables automatically on first start (`EnsureCreated`) so you can run it immediately.
**Before real development, switch to migrations:**

```bash
dotnet tool install --global dotnet-ef
cd backend
dotnet ef migrations add InitialCreate \
  --project src/UkweliCheck.Infrastructure --startup-project src/UkweliCheck.API \
  --output-dir Persistence/Migrations
```

Delete your dev database first (`docker compose ... down -v`) because `EnsureCreated` and migrations do not mix.
After the first migration exists, `Program.cs` applies migrations automatically on startup.
Commit the generated `Persistence/Migrations` folder.

## Run the tests

```bash
cd backend && dotnet test                                   # domain rules
cd ai-service && pip install -r requirements.txt && pytest  # AI service contract
```

## Troubleshooting

| Symptom | Cause / fix |
|---|---|
| API exits: "Jwt:Key must be set" | Set `Jwt__Key` (>= 32 chars). Docker reads `JWT_KEY` from `.env`. |
| Status panel shows "AI service: unreachable" | AI service not running, or `Ai__ApiKey` differs from `AI_API_KEY`. |
| Login returns 401 for the admin | Seed runs only when `Seed__AdminEmail/Password` are set; the password must meet the policy (>= 10 chars). |
| Docker build fails fetching fonts | Allow network access, or the build can use cached fonts; font inlining is already disabled in `angular.json`. |
| `relation "AspNetUsers" does not exist` | You switched to migrations without recreating the database. Drop it and restart. |
| Port already in use | Change the left side of the port mapping in `docker-compose.yml`. |
