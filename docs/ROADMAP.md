# Implementation roadmap

Estimates assume one developer and controlled scope. They are planning aids, not delivery promises.

## Milestone 01: System foundation (this stub)

- [x] Repository structure and documentation
- [x] .NET Clean Architecture solution (Domain, Application, Infrastructure, API, tests)
- [x] PostgreSQL + EF Core context and entity configurations
- [x] Identity, JWT, role and permission seeding, permission-based authorization
- [x] Angular 20 shell: public home, login, staff dashboard
- [x] FastAPI service with API-key protection, language detection and claim extraction stubs
- [x] .NET to Python integration (`/system/status`, language detection on claim create)
- [x] Docker Compose development environment
- [ ] **Your tasks to close the milestone:** generate the first EF migration; run the verify checklist in `SETUP.md`; create the GitHub repo and push; add CI (below)

### Close-out tasks, in order

1. `git init`, commit, push to GitHub (private).
2. Generate and commit `InitialCreate` migration (see SETUP.md).
3. Add GitHub Actions: restore, build and test .NET; `npm ci` and `ng build`; `pytest`; `docker build` for each image.
4. Add refresh-token rotation and move the browser token to an HttpOnly cookie (security doc, section 2).
5. Add user and role management endpoints (`/users`, `/roles`, `/permissions`) and an admin screen.
6. Add audit logging via an EF `SaveChanges` interceptor.

## Milestone 02: Sources and article management (weeks 3-4)

Source CRUD (with collection rules and rate limits), `SourceCollectionRuns`, RSS collector as a Hangfire recurring job,
article extraction, content hashing and duplicate detection, article versions, OpenSearch indexing, article search page.
**Done when:** Kenyan RSS feeds populate a searchable article list and re-running a collection creates no duplicates.

## Milestone 03: AI claim detection (weeks 5-6)

Replace stubs with evaluated models, build the evaluation dataset first (Kenyan English and Kiswahili, positive and negative
examples), `AIAnalysisJobs/Results/ModelVersions`, article-processing job, claim review queue in Angular.
**Done when:** extracted claims trace back to exact article text and a researcher can accept, edit or reject each one.

## Milestone 04: Evidence intelligence (weeks 7-8)

Evidence items and uploads (object storage), pgvector embeddings, similar-claim detection and claim groups, evidence retrieval
across OpenSearch and pgvector, supports/contradicts/context linking with exact passages.

## Milestone 05: Fact-checking workflow (weeks 9-10)

Investigation workspace, fact-check drafting, preliminary AI-assisted assessment (advisory only), review and approval states,
fact-check versioning, verdict rationale, correction requests.

## Milestone 06: Public platform (weeks 11-12)

Public report pages with methodology and visible uncertainty, search, categories, trending claims, citizen submissions with
malware-scanned uploads, notifications, correction reports.

## Milestone 07: Integration, hardening, pilot (weeks 13-16)

Security testing, performance testing, fact-checker evaluation, Data Protection Act review, backups and restore drill,
staging and production deployment, monitoring (Serilog, OpenTelemetry, Prometheus/Grafana, Sentry).

## Later

Image, video and audio analysis; Sheng research track; narrative tracking; RabbitMQ and separate workers when volume demands.

## Definition of done for any feature

- Permission enforced on the API and covered by a test
- Validation and error responses defined
- Audit trail for state changes
- AI outputs carry model name and version and can be corrected by a human
- Docs updated (API doc, ADR if a decision was made)
