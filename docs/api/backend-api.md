# Backend API (ASP.NET Core)

Base path: `/api/v1`. Interactive docs: `/swagger`. Auth: `Authorization: Bearer <JWT>`.
Errors: `400` validation (`{ title, errors }`), `401` unauthenticated, `403` missing permission, `409` rule violation, `500` unexpected.

## Implemented in the stub

| Method | Path | Auth / permission | Purpose |
|---|---|---|---|
| GET | `/system/status` | public | API liveness and AI service reachability |
| GET | `/health` (root) | public | Health check for containers |
| POST | `/auth/register` | public | Create an account (always `PublicUser`) |
| POST | `/auth/login` | public | Returns `{ accessToken, expiresAtUtc }`; lockout after 5 failures |
| GET | `/auth/me` | any signed-in user | Name, roles, permissions |
| GET | `/claims?page=&pageSize=` | `Claims.View` | Paged claim list (max page size 100) |
| POST | `/claims` | `Claims.Create` | Create a claim; language auto-detected if omitted |

Example:

```bash
TOKEN=$(curl -s localhost:5000/api/v1/auth/login -H 'Content-Type: application/json' \
  -d '{"email":"admin@ukwelicheck.local","password":"ChangeMe!12345"}' | jq -r .accessToken)
curl -s localhost:5000/api/v1/claims -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"claimText":"The government announced a new education policy."}'
```

## Planned endpoints (by milestone)

| Milestone | Endpoints |
|---|---|
| 01 close-out | `/auth/refresh`, `/auth/logout`, `/auth/forgot-password`, `/auth/reset-password`, `/users`, `/roles`, `/permissions` |
| 02 | `/sources` (CRUD, `/{id}/collect`, `/{id}/collection-history`), `/articles` (list, get, search, import, `/{id}/process`, `/{id}/claims`) |
| 03 | `/claims/{id}` (get, put), `/claims/{id}/assign`, `/claims/{id}/review`, `/claims/{id}/history`, `/claims/{id}/similar` |
| 04 | `/evidence` (CRUD), `/claims/{id}/evidence` (add, remove) |
| 05 | `/fact-checks` (CRUD), `/{id}/submit`, `/review`, `/approve`, `/publish`, `/request-correction` |
| 06 | `/submissions` (+ assign, review), `/public/reports`, `/public/reports/{slug}`, `/public/trending-claims`, `/public/categories`, `/public/report-correction`, `/analytics/*` |

## Conventions for new endpoints

1. Controller is thin: bind request, call a handler, return result.
2. Every non-public action has `[HasPermission(Permissions.X)]`.
3. Public and administrative endpoints are separate (`/public/...` vs the rest).
4. List endpoints are paginated.
5. State transitions (review, approve, publish) are POST actions that run in a transaction and write an audit entry.
