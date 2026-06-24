# Job Click Portal — Backend

ASP.NET Core 8 + MySQL 8 backend for the Job Click Portal recruitment marketplace / ATS.
Built to serve the already-shipped Angular 19 frontend against the contracts in
`Job-Click-Frontend/docs/planning/06_API_Contract_Assumptions.md` and the data model in
`Job-Click-Frontend/docs/project_doc/Database_ERD.md`.

## Stack

| Concern | Choice |
| --- | --- |
| Runtime | .NET 8 (`net8.0`) |
| Web | ASP.NET Core, controllers, Swagger |
| Data | EF Core 8 + **Pomelo.EntityFrameworkCore.MySql**, snake_case naming |
| CQRS | MediatR + FluentValidation (validation pipeline behavior) |
| Auth | JWT access tokens + rotated refresh tokens, BCrypt password hashing |

## Architecture (Clean Architecture)

```
src/
  JobClick.Domain          // entities (ERD), enums, value objects — no dependencies
  JobClick.Application      // CQRS handlers, DTOs, interfaces, validators (depends on Domain)
  JobClick.Infrastructure   // EF Core DbContext, MySQL, services (JWT, hashing), seeder
  JobClick.Api              // controllers, middleware, composition root (Program.cs)
```

- **Domain** — all ~58 ERD entities grouped by bounded context in `Entities/*.cs`, enums in `Enums/*.cs`.
- **Application** — `IAppDbContext` abstracts EF; features live under `Features/<Feature>/`.
- **Infrastructure** — `AppDbContext` maps the whole model; `DbSeeder` seeds reference data.
- **Api** — thin controllers delegate to MediatR; an exception middleware renders the frontend's `ApiError` shape.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download) (the repo also builds under SDK 9)
- MySQL 8 running locally (or reachable)
- EF Core tools: `dotnet tool install --global dotnet-ef --version 8.*` (or `update`)

## Configuration

Settings resolve from `appsettings.json` ← `appsettings.{Environment}.json` ← environment variables.

| Key | Purpose |
| --- | --- |
| `ConnectionStrings:constring` | MySQL connection string |
| `JwtAuth:Key` | HS256 signing secret (≥ 32 chars) |
| `JwtAuth:Issuer` | token issuer/audience |
| `JwtAuth:TokenLifeTime` | access-token minutes |
| `JwtAuth:RefreshTokenExpiryMinutes` | refresh-token minutes |
| `Database:AutoMigrate` | apply pending migrations on startup (`true` in Development) |
| `Bootstrap:AdminEmail` / `Bootstrap:AdminPassword` | seed a Platform Admin when the password is set |

`appsettings.Development.json` ships with working local defaults (MySQL `root/root`, a dev JWT key,
`AutoMigrate: true`, and a bootstrap admin) so the app runs end-to-end with just a local MySQL server.
**Never commit real secrets** — production values come from environment variables.

## Database setup & migrations

A single `InitialCreate` migration (`src/JobClick.Infrastructure/Persistence/Migrations/`) builds the
entire 65-table schema. Create the database, then apply migrations.

```bash
# 1. create an empty database (one-time)
mysql -u root -p -e "CREATE DATABASE job_click CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;"

# 2. apply migrations
dotnet ef database update \
  --project src/JobClick.Infrastructure/JobClick.Infrastructure.csproj \
  --startup-project src/JobClick.Api/JobClick.Api.csproj
```

In Development (`AutoMigrate: true`) step 2 also runs automatically on startup.

Add a new migration after changing entities:

```bash
dotnet ef migrations add <Name> \
  --project src/JobClick.Infrastructure/JobClick.Infrastructure.csproj \
  --startup-project src/JobClick.Api/JobClick.Api.csproj \
  --output-dir Persistence/Migrations
```

## Run

```bash
dotnet build JobClick_Backend.sln
dotnet run --project src/JobClick.Api/JobClick.Api.csproj
```

- API: `http://127.0.0.1:5100`
- Swagger UI: `http://127.0.0.1:5100/swagger`
- Health: `http://127.0.0.1:5100/health`
- CORS is preconfigured for the Angular app on `http://localhost:4200`.

On first run the seeder inserts the six platform roles, the three subscription plans, and (if
`Bootstrap:AdminPassword` is set) a Platform Admin account.

## API conventions (match the frontend contract)

- **Base path:** `/api/v1`.
- **Casing:** JSON is camelCase; enums serialize to the frontend's `SCREAMING_SNAKE_CASE`
  (e.g. `FULL_TIME`, `PLATFORM_ADMIN`). In MySQL, enums are stored as their readable PascalCase name.
- **Envelopes:** single resource `{ "data": ... }`; lists `{ data, page, pageSize, totalItems, totalPages }`.
- **Errors:** `{ status, code, message, errors? }` (validation errors are field-keyed).
- **Money:** `DECIMAL(18,2)` + per-row currency. **Dates:** UTC ISO-8601.

## Implemented in this pass

**Full data layer** — every ERD table as EF entities + the `InitialCreate` migration (the whole DB is
ready to create), unique business keys, soft-delete filters, JSON columns, and global enum/decimal conventions.

**Auth slice** (`/api/v1/auth/*`) — end to end:

| Method | Path | Purpose |
| --- | --- | --- |
| POST | `/auth/register` | candidate signup |
| POST | `/auth/register-company` | company + admin signup |
| POST | `/auth/login` | → `{ token, refreshToken, expiresAt, user }` |
| POST | `/auth/refresh` | rotate refresh token, new session |
| POST | `/auth/logout` | revoke refresh token |
| POST | `/auth/verify-email` · `/auth/verify-phone` | confirm OTP |
| POST | `/auth/forgot-password` · `/auth/reset-password` | password reset |
| GET | `/auth/me` | current user, roles, active company (requires bearer token) |

> OTPs and reset tokens are **logged** (not emailed) in this slice — wire an email/SMS sender when available.

### Two ERD-review fixes folded in
- `candidate_profile_views` table added (the UI's server-authoritative `profileViews`).
- `interviewers.user_id` is nullable with `name`/`email`, so external (non-user) panelists can be stored.

## Next steps (not in this pass)

Feature slices for Candidate, Jobs, Applications, Company/Team, and Admin follow the same
`Features/<Feature>/` + controller pattern established by Auth. Also pending: real email/SMS delivery,
file storage for uploads, and the recommendation/messaging/billing modules.
