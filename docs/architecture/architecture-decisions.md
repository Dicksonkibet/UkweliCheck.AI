# Architecture Decision Records

Format: **Decision**, **Why**, **Consequences**. Add a new ADR whenever a significant decision is made.

| ADR | Decision | Status |
|---|---|---|
| 001 | Hybrid .NET + Python architecture | Accepted |
| 002 | Clean Architecture for .NET | Accepted |
| 003 | Angular standalone frontend | Accepted |
| 004 | PostgreSQL as primary database | Accepted |
| 005 | OpenSearch for full-text search | Accepted |
| 006 | pgvector for semantic retrieval | Accepted |
| 007 | Hangfire for initial background jobs | Accepted |
| 008 | Human-approved fact-check publication | Accepted |
| 009 | S3-compatible object storage | Accepted |
| 010 | AI model and analysis version tracking | Accepted |
| 011 | Plain handlers instead of MediatR (stub phase) | Accepted |
| 012 | `EnsureCreated` only until first migration | Temporary |
| 013 | Permissions as JWT claims | Accepted, revisit |

## ADR-001: Hybrid .NET and Python
.NET owns the business domain; Python owns AI. **Why:** best tooling for each job. **Consequences:** two runtimes to deploy; a versioned HTTP contract between them.

## ADR-002: Clean Architecture
Domain, Application, Infrastructure, API. **Why:** testable rules, replaceable infrastructure. **Consequences:** more projects and mapping code.

## ADR-003: Angular standalone
Standalone components, signals, lazy routes, `API_BASE_URL` injection token. **Why:** modern Angular, less boilerplate.

## ADR-004: PostgreSQL as system of record
OpenSearch and vector indexes are rebuildable projections. **Consequence:** indexing must tolerate lag and be re-runnable.

## ADR-005 / 006: OpenSearch and pgvector
Keyword search in OpenSearch, semantic similarity via pgvector in Postgres. Revisit if one engine can serve both well enough.

## ADR-007: Hangfire
Simple scheduled and retryable jobs for the MVP. Replace or supplement with RabbitMQ when workers must scale independently.

## ADR-008: Human-approved publication
No code path publishes a verdict without human approval. Enforced in the domain (`FactCheck.Publish`), the API permission model
(`FactChecks.Approve`, `FactChecks.Publish`) and tests.

## ADR-009: Object storage
Files live in S3-compatible storage with metadata and SHA-256 in Postgres. Private by default.

## ADR-010: Model version tracking
Every AI result stores model name and version so outputs can be explained and reproduced.

## ADR-011: Plain handlers instead of MediatR
**Why:** fewer dependencies for the stub; clearer code. **Consequences:** cross-cutting concerns are added manually; revisit when pipelines grow.

## ADR-012: EnsureCreated in the stub
**Why:** run immediately without generated migrations. **Consequence:** must be replaced by committed EF migrations in Milestone 01 close-out. See SETUP.md.

## ADR-013: Permissions as JWT claims
**Why:** simple, no DB lookup per request. **Consequence:** role changes apply only after the token expires (30 minutes) unless tokens are revoked.
Revisit with refresh-token rotation and shorter lifetimes.
