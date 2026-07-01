# MiddleAspNet

Backend API template built with ASP.NET Core, EF Core, MySQL, and Swagger.

## Requirements

- .NET SDK 8
- MySQL 8
- Git

Check your .NET SDK:

```powershell
dotnet --version
```

## Clone Project

```powershell
git clone <repository-url>
cd MiddleAspNet
```

Replace `<repository-url>` with the Git URL of this project.

## Restore Packages

```powershell
dotnet restore
```

## Configure Database

Create a local development settings file:

```powershell
copy appsettings.json appsettings.Development.json
```

Then edit `appsettings.Development.json` and add the MySQL connection string:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=127.0.0.1;Port=3306;Database=middle_aspnet;User=root;Password=;CharSet=utf8mb4;"
  }
}
```

Create the database in MySQL:

```sql
CREATE DATABASE middle_aspnet CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
```

`appsettings.Development.json` is ignored by Git because it contains local machine settings and may contain passwords.

## Install EF Core Tool

If `dotnet ef` is not available, install it:

```powershell
dotnet tool install --global dotnet-ef
```

If it is already installed, update it:

```powershell
dotnet tool update --global dotnet-ef
```

## Apply Database Migrations

Run:

```powershell
dotnet ef database update
```

This applies the existing migrations to your local MySQL database.

## Run Project

```powershell
dotnet run
```

Open Swagger:

```text
http://localhost:5223/swagger
```

If you run with the HTTPS profile, Swagger may be available at:

```text
https://localhost:7030/swagger
```

## Common Commands

Build project:

```powershell
dotnet build
```

Restore packages:

```powershell
dotnet restore
```

Run project:

```powershell
dotnet run
```

## EF Core And Database Commands

Install EF Core CLI tool:

```powershell
dotnet tool install --global dotnet-ef
```

Update EF Core CLI tool:

```powershell
dotnet tool update --global dotnet-ef
```

Check EF Core CLI version:

```powershell
dotnet ef --version
```

Add a new migration after changing entities or `AppDbContext`:

```powershell
dotnet ef migrations add MigrationName
```

Add a migration into the `Migrations` folder:

```powershell
dotnet ef migrations add MigrationName -o Migrations
```

Remove the last migration if it has not been applied to the database:

```powershell
dotnet ef migrations remove
```

Force remove the last migration:

```powershell
dotnet ef migrations remove -f
```

List migrations:

```powershell
dotnet ef migrations list
```

Apply migrations:

```powershell
dotnet ef database update
```

Rollback database to a specific migration:

```powershell
dotnet ef database update MigrationName
```

Rollback database to an empty state before the first migration:

```powershell
dotnet ef database update 0
```

Drop the configured database:

```powershell
dotnet ef database drop
```

Drop the configured database without confirmation:

```powershell
dotnet ef database drop -f
```

Generate SQL script for all migrations:

```powershell
dotnet ef migrations script
```

Generate SQL script from one migration to another:

```powershell
dotnet ef migrations script FromMigration ToMigration
```

Generate an idempotent SQL script that can be safely run on different database states:

```powershell
dotnet ef migrations script --idempotent
```

Create the local MySQL database manually:

```sql
CREATE DATABASE middle_aspnet CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
```

Drop the local MySQL database manually:

```sql
DROP DATABASE middle_aspnet;
```

## Notes

- Do not commit `bin/`, `obj/`, `.vs/`, `.idea/`, or local appsettings files.
- Stop the running API before building or creating migrations. If the app is still running, Windows may lock `bin/Debug/net8.0/MiddleAspNet.exe`.
- The first migration is already included in the `Migrations` folder. New developers usually only need to run `dotnet ef database update`.
