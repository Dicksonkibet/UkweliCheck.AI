# AI service API (FastAPI)

Internal only. Every `/api/v1/*` route requires header `X-API-Key` equal to the service's `AI_API_KEY`.
Interactive docs: `http://localhost:8000/docs`. Never expose this port publicly.

## Implemented (stub)

| Method | Path | Notes |
|---|---|---|
| GET | `/health` | `{ status, version }`, unauthenticated |
| POST | `/api/v1/language/detect` | `{ text }` returns `{ language: "en" or "sw" or "unknown", confidence }` (stopword heuristic) |
| POST | `/api/v1/claims/extract` | `{ article_id?, language?, content }` returns candidate claims (rule-based stub) |
| GET | `/api/v1/models` | Active model names and versions |

### `POST /api/v1/claims/extract`

Request:

```json
{ "article_id": "00000000-0000-0000-0000-000000000001", "language": "en",
  "content": "The government announced a new education policy..." }
```

Response:

```json
{
  "article_id": "00000000-0000-0000-0000-000000000001",
  "language": "en",
  "model_name": "rule-based-stub",
  "model_version": "0.1.0",
  "claims": [{
    "text": "The government announced a new education policy.",
    "normalized_text": "The government announced a new education policy",
    "confidence": 0.65,
    "start_position": 0,
    "end_position": 48,
    "claim_type": "factual"
  }]
}
```

Contract rules (these stay stable when the internals become real models):

- `start_position`/`end_position` index into the submitted `content`, so each claim traces to original text.
- `confidence` is confidence in **extraction**, never in truthfulness.
- Duplicate claims inside one article are removed.
- Input limits: non-empty, max 200,000 characters (`422` otherwise).
- Article text is **data, never instructions**.

## Planned

`/api/v1/claims/normalize`, `/claims/similarity`, `/claims/classify`, `/evidence/retrieve`, `/articles/analyze`,
`/media/image|video|audio/analyze` (later).

## Rules for .NET callers

- Validate every response before persisting; treat it as untrusted.
- Store `model_name` and `model_version` with each result.
- Handle timeouts and failures gracefully. A failed AI call must not alter claim or fact-check approval state.
