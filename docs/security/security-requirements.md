# Security requirements

Security is part of the architecture from day one.

## 1. What the stub already does

- ASP.NET Core Identity password hashing, minimum length 10, unique emails, lockout after 5 failures.
- JWT validation (issuer, audience, signature, lifetime) with a key that must be at least 32 characters; the app refuses to start otherwise.
- Permission-based authorization enforced on the server (`[HasPermission]`).
- Public registration only ever creates `PublicUser`.
- AI service requires a shared API key (constant-time comparison) and is bound to localhost in Compose.
- Secrets come from environment variables; `.env` is git-ignored.
- Non-root containers for the AI service and API.

## 2. To do before any real data (Milestone 01 close-out)

| Item | Detail |
|---|---|
| Refresh-token rotation | Short-lived access tokens, rotating refresh tokens, revocation list |
| Browser token storage | The stub keeps the token in `sessionStorage` (XSS-exposed). Move to HttpOnly, Secure, SameSite cookies, or a backend-for-frontend pattern |
| Email verification and password reset | Required before opening registration |
| Rate limiting | Login, registration, submissions, public APIs (ASP.NET Core rate limiter) |
| MFA | Optional, but required for SuperAdmin and Publisher |
| HTTPS and HSTS | Terminate TLS at a reverse proxy; redirect HTTP |
| Security headers | CSP, X-Content-Type-Options, frame protections via nginx |
| Audit logging | Who did what to which record, append-only |
| Secrets management | Move from env files to a secret store in staging and production |

## 3. Authorization rules

- RBAC with granular permissions; users may hold several roles.
- Endpoint-level protection, plus resource ownership checks where relevant.
- Separate public and administrative APIs.
- Remember: permissions live in the JWT (ADR-013), so role changes take effect when the token refreshes.

## 4. Data security

Encrypted backups, restricted database access (app role with least privilege; audit table insert/select only), file-upload
validation (type, size, content sniffing), malware scanning for submitted files, private-by-default object storage, structured logs without personal data.

## 5. AI security

Prompt injection in articles, malicious files, poisoned data, fabricated citations, untrusted model-generated URLs, attempts to extract prompts or secrets.
External content is data, never instructions. See `docs/ai/ai-strategy.md`.

## 6. Legal and ethical review (before pilot)

Kenya Data Protection Act, 2019 and Office of the Data Protection Commissioner guidance; copyright and related rights; website
terms and platform access rules; Media Council Code of Media Practice; constitutional protections for freedom of expression.
Define retention policies, lawful collection procedures, a correction mechanism and a privacy notice. Get qualified legal advice for the final review.

## 7. Verification integrity (product requirements)

1. AI cannot independently publish a verdict.
2. Every published assessment has traceable evidence.
3. Researchers can disagree with AI recommendations.
4. Evidence keeps its original source.
5. Corrections preserve publication history.
6. Uncertainty is visible to readers.
7. Missing evidence does not mean false.
8. Political neutrality applies to every party, candidate and institution.
9. No publisher or person is labelled a misinformation source from an automated prediction alone.
10. Public reports explain their methodology.
