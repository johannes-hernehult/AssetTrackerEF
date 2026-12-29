# AssetTrackerEF

A .NET 10 console app for tracking company assets, using Entity Framework Core and SQL Server.

## Features

- Create, view, update and delete assets, with input validation
- Assets grouped by category, then sorted by purchase date
- Status colors based on a 3-year lifetime
- Add, rename and delete brands and asset types (deleting is blocked while in use)
- Computer, mobile and office assets through inheritance (one table with a discriminator)
- Alternating row colors in tables
- Seed data: 4 offices, 5 brands, 7 asset types and 28 assets

## Asset status

| Time left of the 3-year lifetime | Status |
|---|---|
| Under 3 months, or expired | Red |
| 3 to under 6 months | Yellow |
| 6 months or more | Normal |

## Controls

- Type a menu number and press Enter
- `q` goes back, cancels the current action or exits from the main menu
- When updating an asset, press Enter to keep the current value

## Requirements

- .NET 10 SDK
- Docker
- EF Core CLI: `dotnet tool install --global dotnet-ef --version "10.*"`
- A terminal with ANSI color support (colors are chosen for a dark background)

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
| `Services/` | Asset, brand and type services, status calculation |
| `Views/` | Menus and screens |
| `Helpers/` | Input validation and screen formatting |

## Planned

- **Level 3:** currency conversion (fixed rates) and reports
- **Level 4:** search, filtering and export (TXT, CSV, JSON)