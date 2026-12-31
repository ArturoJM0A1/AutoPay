# AutoPay

Blazor payment-operations workspace based on the supplied glassmorphism dashboard reference.

## Stack

- ASP.NET Core Blazor Web App
- .NET 11 STS
- Interactive Server rendering
- File-backed JSON persistence (no database or third-party NuGet dependencies)

## Run locally

Install the .NET 11 SDK and ASP.NET Core 11 runtime, then:

```bash
dotnet --list-runtimes
dotnet restore AutoPay/AutoPay.csproj
dotnet run --project AutoPay/AutoPay.csproj
```

For a framework-dependent ASP.NET Core app, the runtime list should include both `Microsoft.NETCore.App 11.0.x` and `Microsoft.AspNetCore.App 11.0.x`.

Open the HTTPS or HTTP URL printed by the application.

## Included areas

- **Dashboard:** balance, monthly profit, payment totals, health indicator, category filters, interactive calendar, plan selector, provider summaries and upcoming schedules.
- **Payments:** create schedules, search/filter, mark a schedule paid or cancel it.
- **Transactions:** searchable activity register with totals and statuses.
- **Customers:** customer cards and active/paused status.
- **Settings:** workspace identity, currency preference, notification toggles, approval preference and provider enable/disable controls.

## Data and financial integration boundary

The first run seeds clearly fictional demonstration data. Changes are persisted in `AutoPay/App_Data/autopay-store.json` (created at runtime and not committed). This is a single-workspace prototype. Marking a payment paid creates a local transaction record only: **the app does not connect to a bank, card network, Wise, Dropbox, or any payment processor, and it does not move money**.

Before production use, replace `PaymentStore` with a tenant-aware database, add authentication/authorization, secrets management, audit trails, idempotent payment jobs, provider adapters and signed webhook handling. Do not store raw card details in this app.

## Project structure

```
AutoPay/
  Components/
    Layout/MainLayout.razor
    Pages/
      Home.razor
      Payments.razor
      Transactions.razor
      Customers.razor
      Settings.razor
  Models/AppModels.cs
  Services/PaymentStore.cs
  wwwroot/css/app.css
  Program.cs
```

## CI

GitHub Actions restores and builds the .NET 11 project on pushes and pull requests to `main`.
