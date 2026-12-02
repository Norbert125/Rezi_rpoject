---
type: doc
status: draft
tags: [rezi, readme, rezidentiat, dotnet]
relatedTo: [rezi-project]
---

# Rezi

Rezi is a .NET 10 app about the Romanian medical residency exam (rezidențiat, domain Medicină).
You enter an exam score and it shows where that score would have placed you:

- your **national rank** in every year we have data for, how many candidates were ahead of you, and
  what share of candidates you beat
- your rank **inside every county** (counties × years grid, colored by how well you'd have done)
- whether the rank would have been **enough for a residency place**, compared with the number of
  places per specialty that year

Logged-in users can save scores and get a live notification with their new rank when a new year's
results are imported.

> Status: in development. The requirement table below shows what is done.

## Architecture

```
 Rezi (.NET MAUI, Windows)            Rezi.Api (ASP.NET Core)              PostgreSQL
 ┌──────────────────────┐  HTTPS     ┌─────────────────────────┐  EF Core ┌────────────────┐
 │ Score | Ranking      │ ─────────► │ REST /api/v1/*          │ ───────► │ results, seats,│
 │ Specialties          │  cookies   │ Identity (cookies)      │          │ counties,      │
 │ My scores | Admin    │ ◄───────── │ SignalR /hubs/live      │          │ saved scores,  │
 └──────────────────────┘  SignalR   └─────────────────────────┘          │ users          │
                                                                          └────────────────┘
          Rezi.AppHost (Aspire) starts PostgreSQL and the API for development
```

The server follows Clean Architecture. Dependencies point inward:
**Api → Infrastructure → Application → Domain**.

| Project | Responsibility |
|---|---|
| `Rezi.Domain` | Entities, domain exceptions, the standing calculation (no EF Core, no HTTP) |
| `Rezi.Application` | Use cases: standing, ranking list, imports, saved scores; CSV parsers |
| `Rezi.Infrastructure` | EF Core `AppDbContext` for PostgreSQL, migrations, county seed data |
| `Rezi.Contracts` | Request/response types shared by the API and the MAUI app |
| `Rezi.Api` | Minimal-API endpoints, Identity, SignalR hub, error handling, rate limiting |
| `Rezi` | .NET MAUI client (MVVM with CommunityToolkit.Mvvm); talks only to the API |
| `Rezi.AppHost`, `Rezi.ServiceDefaults` | Aspire orchestration, OpenTelemetry, health checks |
| `Rezi.Tests` | xUnit unit tests and integration tests against a real PostgreSQL |

**How a standing is calculated:** for each year, `rank = 1 + number of candidates with a higher
score` (ties share the better rank). The same count runs per county. "Enough for a place" compares
the rank with the total number of places that year, assuming everyone ahead takes one place.

## Tech stack

.NET 10 · ASP.NET Core minimal APIs · EF Core + Npgsql (PostgreSQL) · ASP.NET Core Identity ·
SignalR · OpenAPI + Scalar · .NET Aspire · .NET MAUI + CommunityToolkit.Mvvm · xUnit +
Testcontainers

## Running it

**Prerequisites**
- .NET 10 SDK
- Visual Studio 2026 with the *ASP.NET and web development* and *.NET Multi-platform App UI
  development* workloads
- Docker Desktop (Aspire runs PostgreSQL in a container; the integration tests do too)

**Steps**
1. Clone the repository.
2. Set the admin account (stored in user-secrets, never in the repository):
   ```
   dotnet user-secrets set "Admin:Email" "admin@rezi.local" --project Rezi.Api
   dotnet user-secrets set "Admin:Password" "<choose a password>" --project Rezi.Api
   ```
3. In Visual Studio, set **multiple startup projects**: `Rezi.AppHost` and `Rezi`. Press F5.
   The Aspire dashboard opens with PostgreSQL and the API; migrations run automatically.
4. In the app, log in with the admin account, open **Admin**, and import the data (below).
5. API documentation: `https://localhost:7279/scalar`.

**Tests:** `dotnet test` (Docker must be running).

## Data

The exam data is **not in this repository**: the official files contain candidates' names. Rezi never
stores names; only rank, contest number, county and scores are imported.

| File | Source | Format |
|---|---|---|
| Ranking, one per year | official classification (rezidentiat.ms.ro), CSV | `Pozitie,Nr_Concurs,Judet,Nume_Prenume,Scor_Simplu,Scor_Ponderat,source_file` |
| Places, one per year | `locuri` PDF from rezidentiat.ms.ro (MEDICINĂ table), converted to CSV | needs the `Specialitate` and `Total` columns |

The year is chosen when uploading. Importing a year again replaces it in one transaction.

## Implemented requirements

Points refer to the course's point system. Status is updated as features are finished.

| § | Requirement | Where | Status |
|---|---|---|---|
| 1.7a | Git repository with meaningful history | this repo | in progress |
| 1.7b | README: how to run, architecture, requirement list | this file | in progress |
| 2.1a | REST: proper methods, status codes, resources | `Rezi.Api` endpoints | planned |
| 2.2a, b | OpenAPI description + Scalar UI | `Rezi.Api` | planned |
| 2.3a | Central error handling with ProblemDetails (400 / 404 / 409) | `Rezi.Api/DomainExceptionHandler.cs` | done |
| 2.3b | Validation of all input, ValidationProblemDetails | endpoint parameters, `SaveScoreRequest`, CSV parsers | done |
| 2.5a | SignalR server push (new-year rank alerts) | `Rezi.Api/LiveHub.cs`, `Rezi/LiveClient.cs` | done |
| 3.1a | ASP.NET Core Identity with cookie authentication | `Rezi.Api/AuthEndpoints.cs`, `AdminSeeder.cs` | done |
| 3.2c | Users can only see and change their own saved scores | `Rezi.Application/SavedScoreService.cs` | done |
| 3.3d | Safe file upload (admin only; size, type, content checks) | `Rezi.Api/ImportEndpoints.cs` | done |
| 5.1b | PostgreSQL with EF Core | `Rezi.Infrastructure` | done |
| 5.2d | Keyset pagination on the ranking list | `Rezi.Application/RankingService.cs` | done |
| 5.3e | Import runs in one transaction | `Rezi.Application/Imports/RankingImporter.cs` | done |
| 6.3a | At least 10 automated tests | `Rezi.Tests` | in progress |
| 6.3e | Integration tests with WebApplicationFactory | `Rezi.Tests` | planned |
| 6.6b | Nullable reference types enforced, warnings as errors | `Directory.Build.props` | done |
| 7e | Clean Architecture layering | solution | planned |

Also in the code (not claimed unless needed): rate limiting with two policies (2.1e), exception
hierarchy (2.3c), admin role (3.2a), secrets outside the repository (3.3c), indexes (5.1e), DTO
projection (5.2c), HasData seeding (5.4a), output caching with eviction (9i, 9f), Aspire (10.1a, b),
Testcontainers (6.3d), edge-case tests (6.3h), OpenTelemetry (6.4f), health checks (6.6a).
