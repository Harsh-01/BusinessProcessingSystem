# Database (MySQL) Setup

This document contains the MySQL setup and the EF6 Code First mapping for the API.
Run [`db/schema.sql`](../db/schema.sql) using the MySQL client or MySQL Workbench.

## Entity Framework Code First

The API uses EF6 with the MySQL provider. `BpsDbContext` maps `TaskItem` to
the `tasks` table, including the existing snake_case columns. The task
repository uses EF when `UseDatabase` is `true` and keeps the sample-data
fallback when it is `false`.

The current schema is intentionally not auto-created or migrated. After the
database details are supplied, set `UseDatabase=true` and replace the `BpsDb`
connection string in the active configuration file.

## How to run

 - With the MySQL client:

```powershell
mysql -u root -p < db/schema.sql
```

## Connection string

Example `Web.config` for the .NET Framework API:

```xml
<connectionStrings>
  <add name="BpsDb" connectionString="Server=localhost;Port=3306;Database=bpsdb;Uid=root;Pwd=YourPassword;" providerName="MySql.Data.MySqlClient" />
</connectionStrings>
```
