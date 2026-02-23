# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

Companion code for the book "Programming APIs with C# and .NET" (Packt). Each chapter is a standalone project (its own .sln/.csproj) — there is no top-level solution file.

## Build & Run Commands

Each chapter project is built and run independently from its own directory:

```bash
# ASP.NET Core API projects (Chapters 03-05, 08 DTO/Options)
cd Chapter03 && dotnet build
dotnet run --project Chapter03

# Azure Functions projects (Chapters 06-07)
cd Chapter06/FunctionsChapter06 && dotnet build
cd Chapter07/DurableFunctionsChapter07 && dotnet build

# Tests (Chapter 08 — xunit)
dotnet test Chapter08/TableStorage/TableStorage/AzureTableStorageTests
dotnet test Chapter08/TableStorage/TableStorage/TableStorageTests
```

## Target Frameworks

- **Chapters 03, 04, 05, 08 (DTO/Options):** .NET 7.0 (`net7.0`), ASP.NET Core Web SDK
- **Chapters 06, 07, 08 (TableStorage), 09:** .NET 8.0 (`net8.0`)

## Architecture (ASP.NET Core Chapters)

Chapters 03–05 and 08 (DTO/Options) follow the same layered pattern:

- **Controllers/** — API controllers (e.g., `CarController`)
- **Data/Entities/** — domain models (e.g., `Car`)
- **Data/DTOs/** — data transfer objects (e.g., `CarDto`)
- **Data/Repositories/** — data access using Dapper against SQL Server
- **Data/Interfaces/** — repository/service interfaces + DI extension registration (`Extensions.cs`)
- **Data/Profiles/** — AutoMapper profiles mapping entities to DTOs
- **Services/** — business logic layer (e.g., `CarService`)
- **Program.cs** — app startup, DI registration, middleware pipeline

## Key Libraries & Patterns

- **Dapper + Dapper.SqlBuilder** for data access (not Entity Framework)
- **AutoMapper** for entity-to-DTO mapping
- **FluentValidation** (Chapter 08 Options project)
- **Swashbuckle** for Swagger/OpenAPI
- **Azure Functions isolated worker model** (Chapters 06–07)
- **Azure.Data.Tables** for Table Storage (Chapter 08)
- **Azure.Identity** for auth (Chapter 09 ClientApp)

## Database

SQL Server 2022 in Docker. Setup files are in `Docker/`:

- `Start-DatabaseContainer.ps1` — starts the container (name: `aspnet-core-api-database`, port 1433, SA password: `P4ssw@rd`)
- `CreateDatabase.sql` — creates the `Cars` database, table, and bulk-imports `Automobile.csv`
- `Automobile.csv` — seed data (399 car records)

Connection string in `appsettings.json` defaults to `localhost` with integrated security — adjust for Docker's SA authentication when running against the container.