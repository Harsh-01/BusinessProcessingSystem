# Business Processing System

This repository contains the foundational scaffolding for the Business Processing System (BPS): a .NET-based API, an Angular UI, and SQL Server backing store.

## Contents
- `api/` — .NET Web API project (ASP.NET / .NET Framework)
- `ui/` — Angular frontend project
- `docs/` — Documentation and quick-start guides

## Goals
- Provide a .NET API with Swagger documentation
- Provide an Angular UI that calls the API
- Use SQL Server with a `Tasks` table

## Prerequisites
- Windows
- Visual Studio (for .NET Framework projects) or .NET SDK (for modern .NET)
- Node.js & npm
- Angular CLI (`npm i -g @angular/cli`)
- SQL Server (LocalDB, Express, or full SQL Server)

## Quick Start (high level)

1. Database

 - Create database and table using `docs/DB.md` script.

2. API (ASP.NET / .NET Framework)

 - Open Visual Studio and create an "ASP.NET Web Application" targeting .NET Framework.
 - Choose Web API template. Add NuGet package `Swashbuckle` (Swashbuckle.Core or Swashbuckle.AspNetCore depending on runtime).
 - Configure connection string in `Web.config` (example below).

Example `Web.config` connection string (replace values):

```xml
<connectionStrings>
  <add name="BpsDb" connectionString="Server=localhost;Database=BpsDb;User Id=sa;Password=your_password;" providerName="System.Data.SqlClient" />
</connectionStrings>
```

 - Build and run the API; Swagger UI will be available at `/swagger` or `/swagger/ui` depending on Swashbuckle version.

3. UI (Angular)

 - From workspace root, scaffold an Angular app:

```bash
npm i -g @angular/cli
ng new bps-ui
cd bps-ui
ng serve
```

 - Implement an HTTP service that calls the API endpoints (see `docs/UI.md`).

4. Run & Verify

 - Start SQL Server.
 - Ensure the API can connect to the DB.
 - Start the API and navigate to Swagger to test endpoints.
 - Start the Angular dev server and ensure the component displays tasks from the API.

## API endpoints (suggested)
- `GET /api/health` — returns 200 OK
- `GET /api/tasks` — list tasks
- `GET /api/tasks/{id}` — get task
- `POST /api/tasks` — create task
- `PUT /api/tasks/{id}` — update task
- `DELETE /api/tasks/{id}` — delete task

## SQL: Tasks table (see `docs/DB.md`)

```sql
CREATE TABLE Tasks (
  Id INT IDENTITY(1,1) PRIMARY KEY,
  Title NVARCHAR(200) NOT NULL,
  Description NVARCHAR(MAX) NULL,
  IsComplete BIT NOT NULL DEFAULT 0,
  CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
);
```

## Git: commit & push to `main`

```bash
git add .
git commit -m "chore: add README and docs"
git push origin main
```

## Docs
- See `docs/API.md`, `docs/UI.md`, and `docs/DB.md` for examples and snippets.

If you want, I can also scaffold the `api/` and `ui/` folders now — tell me which .NET runtime you prefer (classic .NET Framework or modern .NET 6+/7/8).
