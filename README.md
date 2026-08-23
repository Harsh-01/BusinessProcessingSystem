# Business Processing System

This repository contains the foundational Business Processing System (BPS): a .NET Framework Web API, an Angular UI, and a PostgreSQL database schema.

## Contents
- `api/` — ASP.NET Web API 2 project targeting .NET Framework 4.8
- `ui/` — Angular frontend project with an HTTP service
- `db/schema.sql` — PostgreSQL database and `tasks` table setup
- `docs/` — Documentation and quick-start guides

## Goals
- Provide a .NET API with Swagger documentation
- Provide an Angular UI that calls the API
- Use PostgreSQL with a `tasks` table

## Prerequisites
- Windows
- Visual Studio (for .NET Framework projects) or .NET SDK (for modern .NET)
- Node.js & npm
- Angular CLI (`npm i -g @angular/cli`)
- PostgreSQL 14+ and `psql` (or another PostgreSQL client)

## Quick Start

1. API

 - Open `api/Bps.Api.sln` in Visual Studio, restore NuGet packages, and run the API.
 - Before the first run, right-click `api/setup-urlacl.cmd`, choose **Run as administrator**, and allow it to register the local HTTP URL permission.
 - Confirm the script prints `API URL permission configured`; if it does not, open **Windows PowerShell as Administrator** and run `netsh http add urlacl url=http://+:5357/ user="%USERDOMAIN%\%USERNAME%" listen=yes`.
 - Swagger UI is available at `http://localhost:5357/swagger/ui/index`.
 - The API uses sample in-memory tasks by default, so PostgreSQL is not required for the initial smoke test.

2. UI

```powershell
cd ui
npm install
npm start
```

Open `http://localhost:4200` to view tasks fetched from `http://localhost:5357`. The API CORS policy allows this local origin.

3. Database (when ready)
 - Run `db/schema.sql` with `psql -U postgres -f db/schema.sql`.
 - Set `UseDatabase` to `true` in `api/Web.config`.
 - Replace the PostgreSQL username and password in the `BpsDb` connection string.

## Docs
- See `docs/API.md`, `docs/UI.md`, and `docs/DB.md` for examples and snippets.

## API Architecture

The API is organized into four layers within the `api/` project:

- `Domain/` — business entities with no infrastructure or HTTP dependencies.
- `Application/` — use cases and repository contracts.
- `Infrastructure/` — PostgreSQL and in-memory persistence implementations.
- `Presentation/` — Web API controllers, Swagger, and composition-root configuration.

Dependencies point inward: Presentation starts Application, Application depends on abstractions, and Infrastructure implements those abstractions.

