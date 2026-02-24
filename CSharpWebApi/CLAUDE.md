# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

Custom solution for the book "Programming APIs with C# and .NET" (Packt). This is a multi-project .NET 10 codebase (pinned via `global.json`) that builds an ASP.NET Core Web API backed by Entity Framework Core and SQL Server.

## Build & Run

```bash
# Build the API
dotnet build CSharpWebApi/CSharpWebApi

# Run the API (HTTP :5148, HTTPS :7051)
dotnet run --project CSharpWebApi/CSharpWebApi

# EF Core tool (installed as local tool)
dotnet tool restore
dotnet ef --project CSharpWebApi/CSharpWebApi
```

## Database

SQL Server 2022 in Docker. Build and start from the `Docker/` directory:

```powershell
./Docker/New-DockerImage.ps1    # build image
./Docker/Start-DatabaseContainer.ps1  # run container (port 1433)
```

- **Container:** `aspnet-core-api-database`, port 1433
- **Credentials:** `sa` / `P4ssw@rd`
- **Database:** `Cars` — single keyless table with 398 auto records bulk-imported from `Automobile.csv`
- **Connection string** is hardcoded in `DbContext/CarsContext.cs` (with `TrustServerCertificate=True` for the self-signed Docker cert)

## Project Structure

```
CSharpWebApi/
├── CSharpWebApi/   # ASP.NET Core Web API (controllers + OpenAPI)
├── Model/          # Domain entities (Car — keyless, data-annotation mapped)
├── DbContext/       # EF Core DbContext (CarsContext, SQL Server provider)
└── Docker/         # Dockerfile, SQL init script, seed CSV, PowerShell helpers
```

Projects are independent (no .sln file). Each has its own `.csproj` targeting `net10.0`.

## Architecture

- **CSharpWebApi** — controller-based API with OpenAPI (`MapOpenApi` in dev). Standard ASP.NET Core pipeline: controllers, authorization middleware, HTTPS redirection.
- **Model** — `Car` entity uses `[Keyless]` (no primary key), `[Column]` annotations for SQL column mapping, and nullable types for columns with missing data (`Mpg`, `Horsepower`).
- **DbContext** — `CarsContext` is a partial class scaffolded by EF Core (`DbSet<Car> Cars`). Connection string is in `OnConfiguring`.

## Key Dependencies

- **Entity Framework Core** (SqlServer + Design) v10.0.3 — ORM and migrations
- **Microsoft.AspNetCore.OpenApi** v10.0.3 — OpenAPI document generation
- **dotnet-ef** v10.0.3 — local CLI tool for migrations/scaffolding