# System architecture

## Principle

UkweliCheck AI is an **evidence-management and verification platform**, not an AI that decides truth.
AI assists with research, analysis and discovery. The process stays traceable, explainable and human-reviewed.

## Shape: modular monolith plus a separate AI service

We start with one .NET application (modular, Clean Architecture) and one independently deployed Python service.
This avoids premature microservices and keeps the option to scale parts later.

```mermaid
flowchart LR
  subgraph Client
    NG[Angular 20<br/>Public portal / Research workspace / Admin]
  end
  subgraph Backend
    API[ASP.NET Core API<br/>auth, business rules, workflows]
    JOBS[Hangfire jobs<br/>collection, processing]
  end
  AI[FastAPI AI service<br/>NLP, embeddings, extraction]
  PG[(PostgreSQL + pgvector<br/>system of record)]
  OS[(OpenSearch<br/>search projection)]
  S3[(S3 / MinIO<br/>files)]

  NG -->|HTTPS /api/v1| API
  API --> PG
  API -->|X-API-Key| AI
  JOBS --> PG
  JOBS --> AI
  API --> OS
  API --> S3
```

## Responsibilities

| Component | Owns | Does not own |
|---|---|---|
| Angular | UI, client-side UX checks | Security decisions |
| ASP.NET Core | Users, permissions, sources, articles, claims, evidence, reviews, publication | ML inference |
| FastAPI | Language detection, claim extraction, embeddings, similarity, media analysis | Users, roles, publication, verdicts |
| PostgreSQL | **Authoritative data** | Full-text relevance ranking |
| OpenSearch / vectors | Searchable **projections** of Postgres data | Being a source of truth |

## Communication

- **Synchronous:** Angular to .NET to Python for short, user-initiated analyses.
- **Asynchronous:** Hangfire (MVP) later RabbitMQ for article processing, bulk extraction, similarity and media analysis.
  Jobs must be **retryable, idempotent and observable**.
- A failed AI call **never** changes a claim's or fact-check's approval state.

## Solution layout (backend)

```
Domain          entities, enums, business rules (no framework dependencies)
Application     use cases, interfaces, validators, DTOs
Infrastructure  EF Core, Identity, AI client, search, storage, jobs
API             controllers, authorization, middleware, Program.cs
```

Dependencies point inward: API -> Infrastructure -> Application -> Domain.

## Claim and fact-check lifecycles

Claim: `New -> PendingReview -> Accepted -> UnderInvestigation -> Investigated -> Closed` (or `Rejected`).

Fact-check: `Draft -> ResearchComplete -> SubmittedForReview -> UnderReview -> Approved -> Published -> Updated/Retracted`.

A claim can have several fact-checks over time. The domain method `FactCheck.Publish` already enforces
"approved and has a verdict before publishing".

## Scaling path

| Stage | Architecture |
|---|---|
| MVP | One .NET app, one Python service |
| Growth | Separate AI and collection workers |
| Expansion | RabbitMQ-based processing |
| Large scale | Independently scalable services |
