# Forecourt EPOS System

A .NET 8 full-stack backoffice EPOS system for petrol forecourt operations.

## Solution Structure

```
ForecourtEPOS/
├── src/
│   ├── ForecourtEPOS.Domain/          # Entities, enums (no dependencies)
│   ├── ForecourtEPOS.Application/     # DTOs, service interfaces
│   ├── ForecourtEPOS.Infrastructure/  # EF Core, service implementations
│   ├── ForecourtEPOS.API/             # ASP.NET Core 8 Web API
│   └── ForecourtEPOS.Client/          # Blazor WebAssembly frontend
└── ForecourtEPOS.sln
```

## Prerequisites

- .NET 8 SDK
- No external database required — uses SQLite (file-based)

## Running the Application

### 1. Start the API

```bash
cd src/ForecourtEPOS.API
dotnet run
```

The API will start on `http://localhost:5000` (or the port shown in the console).
On first run, it automatically creates and migrates the SQLite database with seed data.

Swagger UI: `http://localhost:5000/swagger`

### 2. Start the Blazor Client

In a second terminal:

```bash
cd src/ForecourtEPOS.Client
dotnet run
```

Open the URL shown in the console (typically `http://localhost:5001`).

> **Note:** Update `wwwroot/appsettings.json` with the correct API base URL if it differs from `http://localhost:5000/`.

## Features

### Dashboard
- Real-time pump status overview
- Current shift statistics (total sales, transactions, voids)

### Pump Management (`/pumps`)
- View all pumps with fuel grade and status
- Authorise a pump for delivery
- Record completed fuel delivery (enter volume → calculates total)

### Sales (`/sales`)
- New Sale: barcode scan / product search, basket management, payment tender
- Receipt preview after sale completion
- Sale History: view/void previous transactions

### Products (`/products`)
- Full product inventory with stock levels
- Low-stock and out-of-stock highlighting
- Search by name or barcode

### Reports (`/reports`)
- Open/close shifts with opening/closing float
- Z-report generation on shift close
- Shift history table

## Seed Data

The database is pre-seeded with:

**Fuel Grades:**
- Unleaded 95 — £1.459/L
- Unleaded 98 — £1.589/L
- Diesel — £1.489/L
- Premium Diesel — £1.619/L

**Pumps:** 6 pumps across the 4 fuel grades

**Products:** 6 sample shop products (drinks, food, automotive, confectionery)

## API Reference

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/fuel-grades | List all fuel grades |
| POST | /api/fuel-grades | Create fuel grade |
| PATCH | /api/fuel-grades/{id} | Update fuel grade |
| GET | /api/pumps | List all pumps |
| POST | /api/pumps/{id}/authorise | Authorise pump |
| POST | /api/pumps/{id}/complete | Complete fuel delivery |
| GET | /api/products | List products (search/filter) |
| GET | /api/products/barcode/{barcode} | Look up by barcode |
| POST | /api/products | Create product |
| GET | /api/sales | List sales |
| POST | /api/sales | Create sale |
| POST | /api/sales/{id}/void | Void a sale |
| GET | /api/sales/{id}/receipt | Get receipt text |
| GET | /api/reports/shift/current | Current open shift |
| POST | /api/reports/shift/open | Open a new shift |
| POST | /api/reports/shift/close | Close shift (Z-report) |
| GET | /api/reports/shifts | Shift history |
| GET | /api/reports/eod/{date} | End-of-day report |
| POST | /api/reports/inventory/adjust | Manual stock adjustment |

## Extending the System

- **New fuel grades**: POST to `/api/fuel-grades`
- **New products**: POST to `/api/products`
- **Adding pumps**: Seed data or POST via admin API (extend as needed)
- **Database**: Switch from SQLite to SQL Server by changing the connection string in `appsettings.json` and the EF provider in `Program.cs`
