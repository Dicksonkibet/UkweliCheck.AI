# Database design

PostgreSQL 17 with EF Core. Authoritative store for everything; search indexes are projections.

## Rules

- UUID primary keys; UTC `timestamptz` timestamps.
- Foreign keys and indexes on lookup columns.
- Soft delete only where a business rule needs it.
- JSONB for flexible AI output and audit snapshots, never as a substitute for relational entities.
- Keep history: article versions, fact-check versions.
- Store original URLs and collection timestamps. Distinguish **published at** from **collected at**.
- Critical state transitions run in transactions.
- No multi-tenancy in the MVP.

## Core ideas

1. A **claim exists independently of any article** (the same claim appears in many places).
2. **Evidence exists independently of any fact-check** (one document can support many investigations).
3. Evidence relationship is per claim: `Supports`, `Contradicts`, `ProvidesContext`, `Inconclusive`, with an explanation and exact passage.
4. **Verdicts are editorial decisions**, with a recorded rationale.
5. **No credibility score on sources.** Quality is judged per claim and document.

## Implemented in the stub

| Table | Notes |
|---|---|
| `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, `AspNetRoleClaims`, ... | ASP.NET Core Identity. Permissions are role claims of type `permission`. |
| `sources` | Name, URL, type, language, feed URL, collection method, notes, active flag |
| `articles` | Unique `OriginalUrl`, `ContentHash`, `ProcessingStatus`, `PublishedAt`, `CollectedAt` |
| `claims` | Text, normalized text, language, detection method, status |
| `article_claims` | Links claim to article with exact text, positions, extraction confidence |
| `evidence_items` | Title, type, URL, storage key, hash, dates |
| `claim_evidence` | Relationship, relevant passage, explanation, added-by |
| `verdicts` | Seeded catalogue: True, Mostly True, Misleading, False, Unverified, Outdated, Satire, Needs Context |
| `fact_checks` | Claim link, summary, analysis, verdict + rationale, status, slug, publish date |
| `audit_logs` | JSONB old/new values (writer added in close-out step 6) |

## Planned (by milestone)

| Milestone | Tables |
|---|---|
| 02 | `source_collection_runs`, `article_versions`, `categories`, `article_categories` |
| 03 | `claim_groups`, `claim_group_items`, `ai_analysis_jobs`, `ai_analysis_results` (JSONB), `ai_model_versions` |
| 04 | embeddings columns (pgvector `vector(n)`) on claims and evidence |
| 05 | `fact_check_reviews`, `fact_check_versions`, `fact_check_evidence` |
| 06 | `user_submissions`, `submission_media`, `notifications` |

## Entity relationships

```mermaid
erDiagram
  SOURCES ||--o{ ARTICLES : publishes
  ARTICLES ||--o{ ARTICLE_CLAIMS : contains
  CLAIMS ||--o{ ARTICLE_CLAIMS : "appears in"
  CLAIMS ||--o{ CLAIM_EVIDENCE : has
  EVIDENCE_ITEMS ||--o{ CLAIM_EVIDENCE : "cited by"
  CLAIMS ||--o{ FACT_CHECKS : investigated
  VERDICTS ||--o{ FACT_CHECKS : classifies
  FACT_CHECKS ||--o{ FACT_CHECK_REVIEWS : reviewed
  FACT_CHECKS ||--o{ FACT_CHECK_VERSIONS : versions
  FACT_CHECKS ||--o{ FACT_CHECK_EVIDENCE : cites
  CLAIM_EVIDENCE ||--o{ FACT_CHECK_EVIDENCE : included
  CLAIM_GROUPS ||--o{ CLAIM_GROUP_ITEMS : contains
  CLAIMS ||--o{ CLAIM_GROUP_ITEMS : grouped
```

(Tables prefixed in the diagram but not yet implemented are listed under "Planned".)

## Working with the schema

- Mapping lives in `Infrastructure/Persistence/Configurations` (one `IEntityTypeConfiguration` per entity).
- Add a migration after any model change:
  `dotnet ef migrations add <Name> --project src/UkweliCheck.Infrastructure --startup-project src/UkweliCheck.API --output-dir Persistence/Migrations`
- Never edit an applied migration; add a new one.
- Audit logs are append-only for application users (grant only INSERT/SELECT to the app role in production).
