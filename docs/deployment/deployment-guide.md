# Deployment guide

## Environments

| Environment | Purpose |
|---|---|
| Development | Local machines, Docker Compose in `infrastructure/` |
| Staging | Testing and acceptance, production-like |
| Production | Live public platform |

## The dev Compose file is NOT production-ready

It disables OpenSearch security, uses default dev passwords for optional services, exposes ports for debugging, and uses
`ASPNETCORE_ENVIRONMENT=Development` (Swagger on, detailed behaviour). Do not deploy it as is.

## Starting point: a single VPS

A single VPS is a reasonable first pilot target. Suggested minimum for the stub plus search: 4 vCPU, 8 GB RAM, 80 GB SSD
(OpenSearch is the hungriest). Add more once real AI models and embeddings are introduced.

### Production checklist

1. **Reverse proxy and TLS:** put Caddy or nginx with Let's Encrypt in front; only ports 80/443 public.
2. **Network:** Postgres, AI service, OpenSearch, MinIO reachable only on the internal Docker network (remove host port mappings).
3. **Secrets:** generate strong values for `POSTGRES_PASSWORD`, `JWT_KEY`, `AI_SERVICE_API_KEY`; keep out of git; rotate on staff changes.
4. **Environment:** `ASPNETCORE_ENVIRONMENT=Production`; disable or protect Swagger; remove the seeded admin variables after first start and change the admin password.
5. **OpenSearch:** enable the security plugin and TLS; set a real admin password.
6. **Database:** use EF migrations (not `EnsureCreated`); run the app with a least-privilege DB role.
7. **Backups:** scheduled encrypted Postgres dumps and object-storage backups, stored off the server; **rehearse a restore**.
8. **Monitoring:** health checks, structured logs (Serilog), metrics (Prometheus/Grafana), error tracking (Sentry).
9. **Updates:** pin image versions; scan images and dependencies in CI; apply OS and image security updates regularly.
10. **Legal:** privacy notice, retention policy and Data Protection Act review completed (see security doc).

## CI/CD (GitHub Actions, to be added)

Restore and build .NET; run backend tests; `npm ci`, build and test Angular; install and test Python; build Docker images;
scan dependencies and images; deploy to staging; require manual approval for production.

## Rollback

Keep the previous image tags. Database migrations should be backward compatible for one release so the previous version can run if rollback is needed.
