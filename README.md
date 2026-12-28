# AssetTrackerEF

A .NET 10 console app for tracking company assets, using Entity Framework Core and SQL Server.

## Features (Level 1)

- Add assets, with input validation
- List all assets
- Computer, mobile and office assets through inheritance (one table with a discriminator)
- Asset types, brands and offices stored as separate tables
- Seed data: 4 offices, 5 brands, 7 asset types and 28 assets

## Requirements

- .NET 10 SDK
- Docker
- EF Core CLI: `dotnet tool install --global dotnet-ef --version "10.*"`

## Setup

1. Start SQL Server:

   ```bash
   docker run -e 'ACCEPT_EULA=Y' -e 'MSSQL_SA_PASSWORD=<your password>' -p 1433:1433 --name sql1 -v sqldata:/var/opt/mssql -d mcr.microsoft.com/mssql/server:2022-latest
   ```

   If the container already exists, run `docker start sql1`.

2. Copy the example config, then set your password (and port, if not 1433):

   ```bash
   cp appsettings.example.json appsettings.json
   ```

3. Create the database and run the app:

   ```bash
   dotnet ef database update
   dotnet run
   ```

## Project structure

| Path | Contents |
|---|---|
| `Models/` | `AssetType`, `AssetCategory`, `Brand`, `Office` |
| `Models/Assets/` | `Asset` and its subclasses |
| `Data/` | `AppDbContext`, `SeedData` |
| `Migrations/` | EF Core migrations |
| `Services/` | `AssetService` |
| `Views/` | Menu, add and list views |
| `Helpers/` | Input validation |

## Planned

- **Level 2:** update, delete, sorting and status colors
- **Level 3:** currency conversion (fixed rates) and reports
- **Level 4:** search, filtering and export (TXT, CSV, JSON)