# UkweliCheck AI

**Independent, AI-assisted information verification for Kenya.**

UkweliCheck AI is an evidence-management and verification platform. AI helps find claims and gather
evidence. **People decide verdicts.** The AI cannot publish a verdict on its own.

| Layer | Technology |
|---|---|
| Frontend | Angular 20 (standalone, signals), TypeScript, Bootstrap 5 + SCSS |
| Main backend | ASP.NET Core 9 Web API, Clean Architecture, EF Core, ASP.NET Core Identity + JWT |
| AI service | Python 3.12 + FastAPI (internal only) |
| Database | PostgreSQL 17 (+ pgvector) |
| Search / storage | OpenSearch, S3-compatible storage (MinIO in dev) |
| Deployment | Docker |

## What is in this repository right now (Milestone 01 stub)

This is a **running foundation**, not the finished product. See [docs/SETUP.md](docs/SETUP.md) to start it.

| Area | State |
|---|---|
| Authentication (register, login, `me`), roles, permission-based authorization | Working stub |
| Role and permission seeding, verdict catalogue, bootstrap admin | Working stub |
| Core database model (sources, articles, claims, evidence, fact-checks, audit) | Defined, EF configured |
| Claims: create and list (permission-protected) | Working stub |
| .NET to Python call (language detection, system status) | Working stub |
| Python: language detection and claim extraction | **Heuristic stubs** with the final contract |
| Angular: public home, login, staff dashboard | Working stub |
| Docker Compose (Postgres, AI, API, frontend; OpenSearch and MinIO optional) | Working stub |
| RSS collection, real AI models, evidence search, review workflow, publication | Not started (see roadmap) |

Anything not in that table is intentionally not built yet.

## Repository map

```
backend/            ASP.NET Core solution (Domain, Application, Infrastructure, API, tests)
frontend/ukweli-check-ui/   Angular 20 application
ai-service/         Python FastAPI service
infrastructure/     docker-compose.yml, Dockerfiles, nginx config
docs/               Architecture, database, API, AI, security, deployment, setup, roadmap
scripts/            dev-up.sh, dev-local.sh
```

## Read next

1. [docs/SETUP.md](docs/SETUP.md): run it on your machine.
2. [docs/HOW-IT-WORKS.md](docs/HOW-IT-WORKS.md): a guided tour of the stub and how a request flows.
3. [docs/ROADMAP.md](docs/ROADMAP.md): what we build next, in order.
4. [docs/architecture/system-architecture.md](docs/architecture/system-architecture.md)

## Non-negotiable product rules

1. AI cannot independently publish a verdict.
2. Every published assessment has traceable evidence.
3. Researchers can disagree with AI output.
4. Missing evidence never automatically means "false".
5. No universal credibility score for publishers; no labelling a person or outlet a misinformation source from an automated prediction.
6. Corrections preserve publication history.
