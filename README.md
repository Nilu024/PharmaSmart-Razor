# PharmaSmart Razor

PharmaSmart is a .NET 10 Razor/ASP.NET Core MVC foundation for a pharmacy management system. It uses a three-project architecture, Entity Framework Core, MySQL, and ASP.NET Core Identity-style authentication backed by the application's own user tables.

## Current project state

### Implemented

- Three .NET 10 projects:
  - `src/PharmaSmart.Core` - entity models and reusable unit, FEFO, and GST rules.
  - `src/PharmaSmart.Infrastructure` - EF Core `DbContext`, MySQL mappings, and the initial migration.
  - `src/PharmaSmart.Web` - MVC controllers, Razor views, authentication, and startup configuration.
- Login and logout through a custom `IUserPasswordStore<User>` implementation.
- Role seeding for `Admin`, `Pharmacist`, `Cashier`, and `InventoryManager`.
- Automatic administrator creation on first startup when both administrator environment variables are set.
- Automatic database migration during normal application startup.
- Login rate limiting (10 attempts per fixed 5-minute window per IP address).
- Dashboard counts for medicines, batches expiring within 30 days, and expired batches in stock.
- EF Core entities for 33 pharmacy-domain tables, including medicines, batches, stock movements, purchases, sales, payments, prescriptions, returns, notifications, and audit records.
- FEFO stock-allocation, unit-conversion, and GST tax-split helper rules in `PharmaSmart.Core/Rules.cs`.
- Batch quantity and uniqueness constraints, FEFO ordering indexes, restricted foreign-key deletes, concurrency on batch versions, and audit-log modification protection.
- Manual MySQL triggers that prevent updates and deletes on `audit_logs`.

### Not yet implemented

The data model exists, but the following workflows still need screens and business logic:

- Medicine, category, manufacturer, supplier, and ingredient administration.
- Purchase orders and goods receipts.
- Billing and payment processing.
- FEFO stock reservation and dispensing integrations.
- Prescriptions and restricted-drug registers.
- Sales and purchase returns.
- Expiry actions and reorder suggestions.
- Notifications, reporting, PDFs, Excel exports, and background jobs.
- Automated tests and seed data for non-administrator modules.

The unit, FEFO, and GST helpers are available in the core project but are not yet wired into complete billing and inventory workflows.

## Technology

| Area | Technology |
| --- | --- |
| Runtime | .NET 10 |
| Web framework | ASP.NET Core MVC with Razor views |
| ORM | Entity Framework Core 10 |
| Database | MySQL 8.4 |
| MySQL provider | `Microting.EntityFrameworkCore.MySql` 10.0.12 |
| Authentication | ASP.NET Core Identity components with custom EF-backed user and claims stores |
| UI | Bootstrap 5.3.3 from a CDN plus `wwwroot/site.css` |

## Solution layout

```text
PharmaSmart/
|-- README.md
|-- database/
|   `-- audit_triggers.sql
`-- src/
    |-- PharmaSmart.Core/
    |   |-- Entities.cs
    |   `-- Rules.cs
    |-- PharmaSmart.Infrastructure/
    |   |-- PharmaSmartDbContext.cs
    |   `-- Migrations/
    `-- PharmaSmart.Web/
        |-- Program.cs
        |-- Identity.cs
        |-- Controllers/
        |-- Views/
        `-- wwwroot/
```

There is currently no `.sln` solution file. Run and build commands use the individual project paths.

## Prerequisites

1. Install the .NET 10 SDK.
2. Install MySQL 8.4 or a compatible MySQL-compatible server.
3. Create an empty database for the application.
4. Ensure the database account can create tables and apply migrations.

## Configuration

The web project requires a MySQL connection string named `Default`.

| Setting | Required | Purpose |
| --- | --- | --- |
| `ConnectionStrings__Default` | Yes | MySQL server, database, and credentials |
| `ADMIN_EMAIL` | For first startup | Email for the initially created administrator |
| `ADMIN_PASSWORD` | For first startup | Administrator password |
| `ASPNETCORE_ENVIRONMENT` | Recommended | Set to `Development` or `Production` |

The default password policy requires at least 10 characters.

### PowerShell configuration

```powershell
$env:ConnectionStrings__Default = "Server=localhost;Database=pharmasmart;User=root;Password=<password>"
$env:ADMIN_EMAIL = "admin@pharmasmart.local"
$env:ADMIN_PASSWORD = "<StrongPassword123!>"
$env:ASPNETCORE_ENVIRONMENT = "Development"
```

The administrator password must satisfy both the 10-character minimum and Identity's lowercase, uppercase, digit, and symbol requirements.

The equivalent `appsettings.Development.json` or user-secret configuration keys are:

```json
{
  "ConnectionStrings": {
    "Default": "Server=localhost;Database=pharmasmart;User=root;Password=<password>"
  },
  "ADMIN_EMAIL": "admin@pharmasmart.local",
  "ADMIN_PASSWORD": "<StrongPassword123!>"
}
```

Do not commit real passwords or connection strings.

## Run locally

From the repository root:

```powershell
dotnet restore src/PharmaSmart.Web/PharmaSmart.Web.csproj
dotnet build src/PharmaSmart.Web/PharmaSmart.Web.csproj
dotnet run --project src/PharmaSmart.Web/PharmaSmart.Web.csproj --urls "http://localhost:5000"
```

Then open `http://localhost:5000`.

Normal startup calls `Database.MigrateAsync()`, creates the four default roles, and creates the administrator only if the users table is empty and both admin variables are configured.

To apply the append-only audit triggers after migrations create the database:

```powershell
Get-Content database/audit_triggers.sql -Raw |
  mysql --host=localhost --user=<user> --password <database>
```

## Database migration workflow

The initial migration is already included at:

```text
src/PharmaSmart.Infrastructure/Migrations/20261230050816_InitialCreate.cs
```

Install the EF Core command-line tool only if it is not already available:

```powershell
dotnet tool install --global dotnet-ef
```

Create a new migration after changing EF entities or `OnModelCreating`:

```powershell
dotnet ef migrations add <MigrationName> `
  --project src/PharmaSmart.Infrastructure/PharmaSmart.Infrastructure.csproj `
  --startup-project src/PharmaSmart.Web/PharmaSmart.Web.csproj
```

Apply migrations manually for maintenance:

```powershell
dotnet ef database update `
  --project src/PharmaSmart.Infrastructure/PharmaSmart.Infrastructure.csproj `
  --startup-project src/PharmaSmart.Web/PharmaSmart.Web.csproj
```

## Authentication and authorization

- `/Account/Login` signs in users through `SignInManager<User>`.
- `/Home/Index` requires authorization.
- Logout requires authorization and posts to `/Account/Logout`.
- Session cookies expire after 30 minutes.
- Unauthorized or denied users are redirected to the login page.
- Custom `ClaimsFactory` loads the user's assigned roles and adds role claims.
- Four role names are seeded during startup, but role-based route policies should be added as new modules are introduced.

## Adding a new module

Implement a module across the existing projects rather than placing database, domain, and MVC logic together.

1. **Add domain entities**
   - Add entity classes to [src/PharmaSmart.Core/Entities.cs](src/PharmaSmart.Core/Entities.cs).
   - Add reusable calculations or invariants to [src/PharmaSmart.Core/Rules.cs](src/PharmaSmart.Core/Rules.cs).

2. **Add EF Core mappings**
   - Expose each entity through a `DbSet<T>` in [src/PharmaSmart.Infrastructure/PharmaSmartDbContext.cs](src/PharmaSmart.Infrastructure/PharmaSmartDbContext.cs).
   - Configure table and column names, keys, indexes, relationships, delete behavior, and constraints inside `OnModelCreating`.
   - Prefer `DeleteBehavior.Restrict` for the existing domain model unless an explicit soft-delete or cascade requirement is documented.

3. **Create the migration**
   - Run `dotnet ef migrations add <ModuleName>` from the repository root.
   - Review the generated migration and update SQL/triggers only if the module requires database rules.

4. **Add MVC behavior**
   - Add a controller under `src/PharmaSmart.Web/Controllers`.
   - Accept `PharmaSmartDbContext` through constructor injection.
   - Use async EF Core operations and `CancellationToken` where appropriate.
   - Apply `[Authorize]` at controller or action level and restrict administrative operations by role where required.
   - Keep stock, pricing, FEFO, GST, and idempotency decisions in explicit domain/service code before persisting them.

5. **Add Razor UI**
   - Add views under `src/PharmaSmart.Web/Views/<ControllerName>`.
   - Register navigation in [src/PharmaSmart.Web/Views/Shared/_Layout.cshtml](src/PharmaSmart.Web/Views/Shared/_Layout.cshtml).
   - Reuse the existing `_ViewImports.cshtml` and `_ViewStart.cshtml` conventions.
   - Add POST anti-forgery protection; it is enabled globally in `Program.cs`.

6. **Test the workflow**
   - Build first with `dotnet build src/PharmaSmart.Web/PharmaSmart.Web.csproj`.
   - Test migrations on a disposable database.
   - Verify login, authorization, create/read/update behavior, and MySQL constraints.
   - Add integration tests before wiring business-critical stock or payment changes.

## Development notes

- Normal startup applies pending migrations automatically.
- Design-time startup skips seeding and migration execution.
- Database configuration is supplied by environment configuration rather than a checked-in connection string.
- `EF.IsDesignTime` is used so EF tooling can construct the application context without opening or migrating the application database.
- The web project currently uses a custom user store instead of the default ASP.NET Identity SQL store.
- `AuditLog` inserts are allowed, while updates and deletes are guarded in EF Core and by MySQL triggers.
- All mapped foreign keys use restrict-on-delete unless changed for a specific entity.
- Batch quantities and reserved quantities cannot be negative according to the EF Core check constraint.
- The application has no test project yet.

## Troubleshooting

### `Set ConnectionStrings__Default`

Set `ConnectionStrings__Default` in the shell or configuration provider before starting the web project.

### Database connection fails

Verify MySQL is running, the host and port are reachable, the database exists, and the configured account has migration and table permissions.

### The administrator is not created

Check `ADMIN_EMAIL` and `ADMIN_PASSWORD`. Administrator creation runs only when the `users` table is empty.

### Password validation fails

Use at least 10 characters containing uppercase, lowercase, digits, and symbols.

### HTTPS redirection appears in local development

Configure an HTTPS development certificate or an HTTP launch URL as shown above. Production should use an HTTPS-terminated web host.
