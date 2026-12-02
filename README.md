# Rezi

![CI](https://github.com/Norbert125/Rezi_rpoject/actions/workflows/ci.yml/badge.svg)

Rezi is a .NET 10 app about the Romanian medical residency exam (rezidențiat, domain Medicină).
You enter an exam score and it shows where that score would have placed you:

- your **national rank** in every year we have data for, how many candidates were ahead of you, and
  what share of candidates you beat
- your rank **inside every county** (counties × years grid, colored by how well you'd have done)
- whether the rank would have been **enough for a residency place**, compared with the number of
  places per specialty that year

Logged-in users can save scores and get a live notification with their new rank when a new year's
results are imported. Admins import the yearly data.

**App tabs:** Score · Ranking (full list, page by page) · Specialties (places per year) ·
My scores · Admin (imports) · Account (log in / register).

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
| `Rezi.Domain` | Entities, domain exceptions, the standing and places calculations (no EF Core, no HTTP) |
| `Rezi.Application` | Use cases: standing, ranking list, specialties, imports, saved scores; CSV parsers |
| `Rezi.Infrastructure` | EF Core `AppDbContext` for PostgreSQL (incl. Identity tables), migrations, county seed |
| `Rezi.Contracts` | Request/response types shared by the API and the MAUI app |
| `Rezi.Api` | Minimal-API endpoints, Identity, SignalR hub, error handling, rate limiting, output cache |
| `Rezi` | .NET MAUI client (MVVM with CommunityToolkit.Mvvm); talks only to the API |
| `Rezi.AppHost`, `Rezi.ServiceDefaults` | Aspire orchestration, OpenTelemetry, health checks |
| `Rezi.Tests` | xUnit unit tests and integration tests against a real PostgreSQL |

**How a standing is calculated:** for each year, `rank = 1 + number of candidates with a higher
score` (ties share the better rank). The same count runs per county. "Enough for a place" compares
the rank with the total number of places that year, assuming everyone ahead takes one place.

**Main endpoints** (`/api/v1`): `GET /standing?score`, `GET /results?year&county&afterRank`,
`GET /specialties`, `GET /meta`, `GET|POST|DELETE /scores`, `POST /imports/rankings|places` (admin),
`/auth/*` (register, login, logout, me). SignalR hub: `/hubs/live`.

## Tech stack

.NET 10 · ASP.NET Core minimal APIs · EF Core + Npgsql (PostgreSQL) · ASP.NET Core Identity ·
SignalR · OpenAPI + Scalar · .NET Aspire · .NET MAUI + CommunityToolkit.Mvvm · xUnit +
WebApplicationFactory + Testcontainers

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
   The password needs an uppercase letter, a digit and a symbol.
3. **Start Docker Desktop first** and wait until it shows *Engine running*. The app does not start
   Docker itself; once Docker runs, Aspire starts the PostgreSQL container automatically.
   (Stop Docker with Quit in the tray or `docker desktop stop`, not by killing it.)
   Then, in Visual Studio, set **multiple startup projects**: `Rezi.AppHost` and `Rezi`. Press F5.
   The Aspire dashboard opens with PostgreSQL and the API; migrations run automatically.
4. In the app, log in with the admin account (**Account** tab), open **Admin**, and import the data
   (below).
5. API documentation: `https://localhost:7279/scalar`.

**On Linux:** the server, the database and the tests run on Linux; the MAUI app is Windows only.
See [LINUX.md](LINUX.md) for the full setup.

**Tests:** `dotnet test` runs 26 tests (Docker must be running): unit tests for the standing and
places calculations and both CSV parsers, plus integration tests that start the real API against a
throwaway PostgreSQL container (import → standing, admin-only import, one user cannot delete another
user's score, validation errors). **CI:** GitHub Actions builds the server and runs all tests on
Linux at every push (`.github/workflows/ci.yml`).

## Data

The exam data is **not in this repository**: the official files contain candidates' names. Rezi never
stores names; only rank, contest number, county and scores are imported.

| File | Source | Format |
|---|---|---|
| Ranking, one per year | official classification (rezidentiat.ms.ro), CSV | `Pozitie,Nr_Concurs,Judet,Nume_Prenume,Scor_Simplu,Scor_Ponderat,source_file` |
| Places, one per year | `locuri` PDF from rezidentiat.ms.ro (MEDICINĂ table), converted to CSV | needs the `Specialitate` and `Total` columns |

The year is chosen when uploading. Importing a year again replaces it in one transaction.
Imported so far: rankings 2023–2026, places 2024–2026. The 2026 ranking was converted from the
official classification PDF; it has no contest number, so the number of the result code is used
(`M6547` → 6547), which is also unique per candidate.

## Implemented requirements

Points refer to the course's point system.

| § | Requirement | Where | Status |
|---|---|---|---|
| 1.7a | Git repository with meaningful history | this repo | done |
| 1.7b | README: how to run, architecture, requirement list | this file | done |
| 2.1a | REST: proper methods, status codes (200/201/204/400/401/403/404/409/429), resources | `Rezi.Api/*Endpoints.cs` | done |
| 2.2a, b | OpenAPI description + Scalar UI | `Rezi.Api/Program.cs` | done |
| 2.3a | Central error handling with ProblemDetails | `Rezi.Api/DomainExceptionHandler.cs` | done |
| 2.3b | Validation of all input, ValidationProblemDetails | endpoint parameters, `SaveScoreRequest`, CSV parsers | done |
| 2.5a | SignalR server push (new-year rank alerts) | `Rezi.Api/LiveHub.cs`, `Rezi/LiveClient.cs` | done |
| 3.1a | ASP.NET Core Identity with cookie authentication | `Rezi.Api/AuthEndpoints.cs`, `AdminSeeder.cs` | done |
| 3.2c | Users can only see and change their own saved scores | `Rezi.Application/SavedScoreService.cs` | done |
| 3.3d | Safe file upload (admin only; size, type, content checks) | `Rezi.Api/ImportEndpoints.cs` | done |
| 5.1b | PostgreSQL with EF Core | `Rezi.Infrastructure` | done |
| 5.2d | Keyset pagination on the ranking list | `Rezi.Application/RankingService.cs` | done |
| 5.3e | Import runs in one transaction | `Rezi.Application/Imports/RankingImporter.cs` | done |
| 6.3a | At least 10 automated tests (26) | `Rezi.Tests` | done |
| 6.3e | Integration tests with WebApplicationFactory | `Rezi.Tests/ApiTests.cs` | done |
| 6.6b | Nullable reference types enforced, warnings as errors | `Directory.Build.props` | done |
| 7e | Clean Architecture layering | solution | done |
| 10g | GitHub Actions pipeline with build and tests (runs on Linux at every push) | `.github/workflows/ci.yml` | done |

Also in the code (not claimed unless needed; tests in CI, 6.3g, is the same pipeline as the claimed, so it is not claimed separately): rate limiting with two policies, `public` and `auth`
(2.1e, `Program.cs`) · exception hierarchy (2.3c) · admin role (3.2a) · secrets outside the
repository (3.3c) · indexes (5.1e) · DTO projection (5.2c) · HasData county seed (5.4a) · output
caching with eviction on import (9i, 9f) · Aspire AppHost with PostgreSQL (10.1a, b) · Testcontainers
(6.3d) · bad and edge-case input tests (6.3h) · OpenTelemetry (6.4f) · health check with the database
(6.6a).
