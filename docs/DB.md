# Database (SQL Server) Setup

This document contains SQL to create the `BpsDb` database and the `Tasks` table.

## Create database and table

```sql
-- Create database (run as a user with appropriate privileges)
CREATE DATABASE BpsDb;
GO

USE BpsDb;
GO

CREATE TABLE Tasks (
  Id INT IDENTITY(1,1) PRIMARY KEY,
  Title NVARCHAR(200) NOT NULL,
  Description NVARCHAR(MAX) NULL,
  IsComplete BIT NOT NULL DEFAULT 0,
  CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
);

INSERT INTO Tasks (Title, Description, IsComplete) VALUES
('Sample task 1', 'This is a sample task', 0),
('Sample task 2', 'Another sample', 1);
```

## How to run

 - Use SQL Server Management Studio (SSMS) and run the script in a new query window.
 - Or use `sqlcmd`:

```powershell
sqlcmd -S localhost -U sa -P "YourPassword" -i docs\DB.md
```

## Connection string

Example `Web.config` (for .NET Framework API):

```xml
<connectionStrings>
  <add name="BpsDb" connectionString="Server=localhost;Database=BpsDb;User Id=sa;Password=YourPassword;" providerName="System.Data.SqlClient" />
</connectionStrings>
```
