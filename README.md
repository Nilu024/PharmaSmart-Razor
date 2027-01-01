# PharmaSmart – .NET MVC starter

A fresh ASP.NET Core MVC application for the **Inventory Management** and **Expiry Management** modules.

## Technology

- .NET 10 / C#
- ASP.NET Core MVC + Razor Views (`.cshtml`)
- Entity Framework Core 10
- MySQL through Pomelo EF Core provider
- Bootstrap 5, custom CSS and small vanilla-JavaScript helpers

This is a clean starting project for the two assigned modules, not a completed team-wide pharmacy system. It intentionally keeps the code readable so you can understand and extend it.

## Laptop / environment

The project targets `net10.0` and is suitable for Windows with the .NET 10 SDK installed. You can open `PharmaSmart.sln` in Visual Studio or open this folder in VS Code. It does not require React, Vite, Node.js, or WSL.

## 1. Check .NET

Open **Command Prompt** or **PowerShell**:

```powershell
dotnet --version
```

It should show a 10.x SDK. If you have multiple SDKs, the project uses the .NET 10 target framework.

## 2. Configure MySQL

1. Start your local MySQL server.
2. Create a database:

```sql
CREATE DATABASE pharmasmart_dotnet;
```

3. Open `src/PharmaSmart.Web/appsettings.Development.json`.
4. Replace `YOUR_MYSQL_USER` and `YOUR_PASSWORD` with your local MySQL credentials.

Do not commit real passwords to GitHub.

## 3. Restore and create the database tables

From the folder containing `PharmaSmart.sln`:

```powershell
dotnet restore
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet ef migrations add InitialCreate --project src/PharmaSmart.Web --startup-project src/PharmaSmart.Web
dotnet ef database update --project src/PharmaSmart.Web --startup-project src/PharmaSmart.Web
```

If `dotnet-ef` is already installed, update it instead:

```powershell
dotnet tool update --global dotnet-ef --version 10.0.0
```

## 4. Run

```powershell
dotnet run --project src/PharmaSmart.Web
```

Open the URL printed in the terminal (usually `http://localhost:5xxx` or `https://localhost:7xxx`).

## Module features included

### Medicine catalogue
- Add medicine master records (code, name, category, manufacturer and unit cost)

### Inventory
- Medicine and batch listing
- Add a medicine batch
- Update stock using an IN / OUT movement
- Low-stock list
- FEFO batch ordering (earliest expiry first)
- Stock movement history

### Expiry Management
- Expiring-soon and expired batch alerts
- Expiry action register
- Record a QUARANTINE or DISPOSAL action
- Value-at-risk calculation based on remaining quantity and unit cost

## Important notes

- Initial database tables are created by the EF Core migration commands above.
- The project starts with an empty database; first open **Medicines → Add medicine**, then add batches from **Inventory → Add batch**.
- Expiry alert window defaults to 30 days and can be changed in `ExpiryService`.
- Inventory low-stock threshold defaults to 10 units and can be changed in `InventoryService`.
- This starter contains no login/role system yet. Add your team's shared authentication and other modules when integration requirements are clear.
- If NuGet reports that a provider version is unavailable, check the latest Pomelo release compatible with EF Core 10 and update the package version in the `.csproj`. Do not mix EF Core major versions.

## Main folders

```text
src/PharmaSmart.Web/
  Controllers/       MVC request handlers
  Data/              EF Core database context
  Models/            Database entities and enums
  Services/          Inventory and expiry business logic
  ViewModels/        Data prepared for Razor pages
  Views/             Razor UI
  wwwroot/           CSS and JavaScript
```
