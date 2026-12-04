# How the stub works

A guided tour so you know where to put new code.

## 1. Request flow: "add a claim"

```mermaid
sequenceDiagram
  participant U as Angular (browser)
  participant A as ASP.NET Core API
  participant H as CreateClaimHandler (Application)
  participant P as FastAPI (AI)
  participant D as PostgreSQL

  U->>A: POST /api/v1/claims (Bearer JWT)
  A->>A: JWT valid? has permission "Claims.Create"?
  A->>H: CreateClaimCommand
  H->>H: FluentValidation
  H->>P: POST /api/v1/language/detect (X-API-Key)
  P-->>H: { language, confidence }  (optional: failure is tolerated)
  H->>D: INSERT claim (Status = New)
  H-->>A: ClaimDto
  A-->>U: 201 Created
```

Key points:

- **Permissions are enforced on the API** with `[HasPermission(...)]`, not just hidden in Angular.
- **AI is optional help.** If the AI service is down, the claim is still saved. AI failure never blocks or changes human workflow state.
- Only the **.NET API** talks to Python, using a shared `X-API-Key`. Browsers never call the AI service.

## 2. Where things live

| I want to... | Put it in |
|---|---|
| Add an entity or business rule | `UkweliCheck.Domain` (no framework dependencies) |
| Add a use case (command or query) | `UkweliCheck.Application/Features/<Area>/...` and register it in `DependencyInjection.cs` |
| Add a DB table mapping | `UkweliCheck.Infrastructure/Persistence/Configurations` |
| Call an external system (AI, search, storage) | interface in `Application/Common/Interfaces`, implementation in `Infrastructure` |
| Add an endpoint | `UkweliCheck.API/Controllers`, protected with `[HasPermission]` |
| Add an AI capability | `ai-service/app/services` + router in `app/api/v1` + schema in `app/schemas` |
| Add a screen | `frontend/.../src/app/features/<area>` (staff) or `public/` (readers) |

## 3. Authentication and permissions

1. `DatabaseSeeder` creates roles and stores each role's permissions as role claims (`permission` = `Claims.View`, ...).
2. `JwtTokenService` collects the user's role permissions into the JWT.
3. `[HasPermission("Claims.View")]` becomes the policy `perm:Claims.View`; `PermissionPolicyProvider` builds it on demand and `PermissionHandler` checks the claim.
4. Angular reads `/auth/me` to decide what to show (`auth.can('Claims.Create')`). That is cosmetic. The API decides.

The default role-to-permission map is in `Domain/Security/Permissions.cs`. Change it there; the seeder adds any missing
permissions on the next start.

## 4. The .NET to Python contract

- Calls go through `IAiServiceClient` (Application) implemented by `AiServiceClient` (Infrastructure).
- Python responses are **untrusted input**. Validate shape and ranges before saving.
- `confidence` always means "confidence in this extraction or detection", never "probability the claim is true".
- Python returns model name and version so results can be traced later (`AIAnalysisJobs`, Phase 3).

## 5. Why plain handlers instead of MediatR

Handlers are plain classes injected into controllers. This avoids an extra dependency and licensing questions, and keeps the
code easy to read. If cross-cutting pipelines (validation, logging, transactions) multiply, we can introduce a mediator later
without changing the Domain or the handler logic. See ADR-011.

## 6. Frontend structure

- `core/`: API token, auth service, interceptor, guards, API services.
- `layout/`: public and staff shells.
- `public/`: reader-facing pages. `features/`: staff-facing pages.
- Components are standalone, lazy loaded, and use signals and the `@if`/`@for` control flow.
- The API base URL is injected through the `API_BASE_URL` token in `app.config.ts` (same-origin `/api/v1`).
