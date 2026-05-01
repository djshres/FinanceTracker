# AGENTS.md

## Project
Single-project ASP.NET Core MVC app (.NET 10.0) — personal finance tracker.

## Commands
```
dotnet run              # start dev server
dotnet build            # compile
dotnet ef database update  # apply migrations (creates finance.db if missing)
dotnet ef migrations add <Name>  # create new migration
```

## Architecture
- **Entry point:** `Program.cs` — minimal hosting, registers `FinanceContext` and MVC
- **Database:** SQLite, file `finance.db` at repo root. Connection in `appsettings.json`
- **DbContext:** `Data/FinanceContext.cs` — single DbSet `Transactions`
- **Models:** `Transaction` (Category, Description, Amount, Date, TransactionType), `TransactionType` enum (Expense=0, Income=1)
- **Controllers:** `HomeController` (Index, Privacy, Error), `TransactionsController` (full CRUD)
- **Views:** Razor views under `Views/` matching controllers
- **Migrations:** `Migrations/` — one migration `InitialCreate` already applied

## Notes
- No test project exists. If adding tests, create a separate test project referencing this one.
- No linting, formatting, or CI config. Conventions follow default .NET style.
- `Nullable` and `ImplicitUsings` are enabled in `.csproj`.
- The `finance.db` file and `-shm`/`-wal` SQLite journals are tracked in the repo; consider adding to `.gitignore` if collaborating.
