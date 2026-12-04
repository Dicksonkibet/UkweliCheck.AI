# Backend (ASP.NET Core)

```
src/UkweliCheck.Domain          entities, enums, permissions, business rules
src/UkweliCheck.Application     use cases (handlers), validators, interfaces
src/UkweliCheck.Infrastructure  EF Core, Identity/JWT, AI client, seeding
src/UkweliCheck.API             controllers, authorization, Program.cs
tests/UkweliCheck.Domain.Tests  xUnit tests for business rules
```

Run: `cd src/UkweliCheck.API && dotnet run --launch-profile http` (needs Postgres; see ../docs/SETUP.md).
Test: `dotnet test`. Swagger: http://localhost:5000/swagger. Guided tour: ../docs/HOW-IT-WORKS.md.
