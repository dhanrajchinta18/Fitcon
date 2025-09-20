# Fitcon

Fitcon is an ASP.NET Core 3.1 web application (MVC) that uses Entity Framework Core and ASP.NET Core Identity for authentication and user management.Which allows users to login and access various fitness exercises and recipes to try.On the otherhand the Admin user also has access to modify user details.

Key points
- Target framework: .NET Core 3.1
- Auth: ASP.NET Core Identity (Identity scaffolding present under `Areas/Identity`)
- Database: EF Core (SQL Server). Connection string lives in `appsettings.json` (see `ConnectionStrings:FitconDBContextConnection`).

Quick start

1. Prerequisites
   - .NET Core SDK 3.1
   - SQL Server (LocalDB or SQL Server Express) if you want to run the app with the same DB provider used by the project

2. Restore, build and run

```powershell
dotnet restore
dotnet build
dotnet run
```

By default the project launch settings expose:
- https://localhost:5001
- http://localhost:5000

Configuration
- Edit `appsettings.json` (or `appsettings.Development.json`) to configure the `ConnectionStrings:FitconDBContextConnection` value.
- `Properties/serviceDependencies.json` references the `mssql1` dependency which maps to the connection string used by EF migrations.

Database and migrations

If you need to recreate or update the database:

```powershell
dotnet ef database update
dotnet ef migrations add <Name>
```

Project structure (important folders)
- `Controllers/` - MVC controllers
- `Models/` - model classes
- `Views/` - Razor views
- `Areas/Identity/` - Identity UI and data
- `wwwroot/` - static files (css, js, images, media)

Notes
- This repository contains generated build artifacts under `bin/` and `obj/` — those should be ignored by git (see `.gitignore`).
- The project targets .NET Core 3.1 with EF Core SQL Server packages pinned to 3.1.x in the project file (`Fitcon.csproj`).

License

This is a created for educational purpose
