# AssetTrackerEF

A .NET 10 console app for tracking company assets, using Entity Framework Core and SQL Server.

## Features

- Create, view, update and delete assets, with input validation
- Assets grouped by category, then sorted by purchase date
- Status colors based on a 3-year lifetime
- Add, rename and delete brands and asset types (deleting is blocked while in use)
- Computer, mobile and office assets through inheritance (one table with a discriminator)
- Alternating row colors in tables
- Office view with prices in local currency and the office total
- Reports: asset count and value per office, company total, assets near or past expiry, most expensive assets
- Search by brand, model, office or purchase year
- Filter to expired assets, computers or mobile devices
- Export search results and the office report to TXT, CSV or JSON (saved in `exports/`)
- Seed data: 4 offices, 5 brands, 7 asset types and 28 assets

## Asset status

| Time left of the 3-year lifetime | Status |
|---|---|
| Under 3 months, or expired | Red |
| 3 to under 6 months | Yellow |
| 6 months or more | Normal |

## Currencies

Prices are stored in USD and converted when shown, using fixed example rates in `CurrencyService`.

| Office | Currency | Per 1 USD |
|---|---|---|
| Sweden | SEK | 9.50 |
| USA | USD | 1 |
| Germany | EUR | 0.86 |
| Turkey | TRY | 42 |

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
| `Services/` | Asset, brand and type services, status calculation, currency conversion, export |
| `Reports/` | Report queries and export rows |
| `Views/` | Menus and screens |
| `Helpers/` | Input validation and screen formatting |

## Possible improvements

- Pagination for large lists
- Logging