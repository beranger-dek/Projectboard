# ProjectBoard — API

ProjectBoard is a collaborative Kanban-style task board application. This repository contains the **backend API**, built with ASP.NET Core and a hand-rolled CQS (Command/Query Separation) pattern on top of a Clean Architecture solution — no MediatR, no ORM leaking into the application layer.

> Looking for the Angular client? See [ProjectBoard.Front](https://github.com/beranger-dek/ProjectBoard.Front).

## Features

- **Authentication** — registration and login with JWT bearer tokens, BCrypt password hashing
- **Boards** — create, rename, delete; each board has its own columns, cards and activity log
- **Columns & cards** — add, rename, delete, reorder and move cards between columns (drag & drop friendly)
- **Card details** — descriptions, due dates, priority levels, color labels, comments
- **Assignments** — assign/unassign board members to cards
- **Collaboration** — invite users to a board by email; invitees accept or decline from their own pending-invites list
- **Activity log** — every structural change on a board is recorded with its author and timestamp
- **User profile** — editable display name and avatar color
- **Demo seeding** — a development-only endpoint to seed a fully populated demo board

## Tech stack

| Layer | Technology |
|---|---|
| Runtime | .NET 10 / ASP.NET Core Web API |
| Data access | Entity Framework Core (SQL Server) |
| Auth | JWT Bearer authentication, BCrypt |
| API docs | Swagger / Swashbuckle |

## Architecture

The solution follows **Clean Architecture**, split across five projects. Dependencies only ever point inward — the Domain layer has zero external dependencies.

```
Projectboard.Api              → Controllers, DI composition root, JWT/CORS/Swagger config
Projectboard.Application      → Commands, Queries, Handlers, DTOs, repository interfaces (CQS)
Projectboard.Infrastructure   → EF Core, repository implementations, security services, CQS dispatchers
Projectboard.Domain           → Entities and business rules — no dependencies on any other project
Projectboard.Tools            → Shared CQS contracts (ICommandHandler, IQueryHandler…) and the Result<T> type
```

### The CQS pattern

Instead of MediatR, the API uses a small custom dispatcher:

```
Controller → ICommandDispatcher / IQueryDispatcher → Handler → Repository → Database
```

Commands (writes) and queries (reads) are defined as plain records implementing `ICommandDefinition` / `IQueryDefinition` from `Projectboard.Tools`. Handlers return a functional `Result<T>` instead of throwing exceptions for expected business errors.

### Domain model

Entities follow DDD-ish conventions: private setters, `Entity.Create(...)` factory methods that validate on construction, encapsulated collections exposed only through behavior methods, and an aggregate root (`Board`) that owns its columns, cards, members and activity log.

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, SQL Server Express, or a full instance)

### Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/beranger-dek/projectboard.git
   cd projectboard
   ```

2. Update the connection string in `Projectboard.Api/appsettings.json` (or `appsettings.Development.json`) if your SQL Server instance isn't `localhost\SQLEXPRESS`:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=ProjectboardDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   }
   ```

3. Set a real JWT signing key for anything beyond local development (the committed value is a development-only placeholder):

   ```json
   "Jwt": {
     "Key": "replace-this-with-a-long-random-development-only-secret-key-at-least-32-chars",
     "Issuer": "ProjectboardApi",
     "Audience": "ProjectboardClient"
   }
   ```

4. Apply the EF Core migrations (creates the database):

   ```bash
   dotnet ef database update --project Projectboard.Infrastructure --startup-project Projectboard.Api
   ```

5. Run the API:

   ```bash
   dotnet run --project Projectboard.Api
   ```

   The API listens on `https://localhost:7073` (and `http://localhost:5021`) by default. In development, Swagger UI is available at `/swagger`.

### CORS

The API is configured to allow requests from the Angular dev server at `http://localhost:4200`. Update the `AllowAngularDev` policy in `Program.cs` if your frontend runs elsewhere.

## Project structure

```
Projectboard.Api/
├── Controllers/        # Auth, Boards, Users, Invites
└── Program.cs           # DI wiring, JWT, CORS, Swagger

Projectboard.Application/
├── Features/            # One folder per feature, split into Commands/ and Queries/
├── Dtos/
├── Errors/
└── Interfaces/

Projectboard.Infrastructure/
├── Data/                # AppDbContext, EF configurations, repositories
├── Cqs/                 # CommandDispatcher, QueryDispatcher
├── Security/            # PasswordHasher, TokenService
└── Migrations/

Projectboard.Domain/
└── Entities/            # Board, Column, Card, User, Comment, BoardInvite…

Projectboard.Tools/
├── CommandQuerySeparation/
└── Results/
```

## Roadmap

Priority legend: 🔴 blocker for "it just runs" · 🟡 important polish · 🟢 nice-to-have extension

### 🔴 Make it trivially runnable
- [ ] Docker Compose: SQL Server + API in one `docker compose up`, no local SQL Server / .NET install required
- [ ] Deploy a live, hosted demo (Render / Railway / Fly.io) and link it at the top of this README — the single highest-impact item for someone who won't clone and run the code
- [ ] Wire the existing `seed-demo` endpoint into the setup flow so a fresh instance has data immediately

### 🔴 Correctness & safety
- [ ] Enforce `BoardRole` (Owner/Member) server-side — any member can currently delete a board or remove other members
- [ ] Backend test project (xUnit) — handler-level and domain-entity tests; none exist yet
- [ ] JWT refresh tokens + short-lived access tokens (currently a single long-lived token)
- [ ] Rate limiting on `/auth/login` and `/auth/register`

### 🟡 Polish
- [ ] Forgot/reset password flow
- [ ] GitHub Actions CI: build + test on push
- [ ] Move the JWT key and connection string to user-secrets / environment variables for anything beyond local dev

### 🟢 Nice-to-have extensions
- [ ] "Due date approaching" email reminder (reuses the `IEmailSender` abstraction already in place)
- [ ] Real-time sync across clients (SignalR)
