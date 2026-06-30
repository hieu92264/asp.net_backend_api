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

Add a new migration after changing entities or `AppDbContext`:

```powershell
dotnet ef migrations add MigrationName
```

Apply migrations:

```powershell
dotnet ef database update
```

List migrations:

```powershell
dotnet ef migrations list
```

## Notes

- Do not commit `bin/`, `obj/`, `.vs/`, `.idea/`, or local appsettings files.
- Stop the running API before building or creating migrations. If the app is still running, Windows may lock `bin/Debug/net8.0/MiddleAspNet.exe`.
- The first migration is already included in the `Migrations` folder. New developers usually only need to run `dotnet ef database update`.
