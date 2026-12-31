using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaSmart.Core.Entities;
using PharmaSmart.Infrastructure;
using PharmaSmart.Web;

var builder = WebApplication.CreateBuilder(args);
var cs = builder.Configuration.GetConnectionString("Default") ?? throw new InvalidOperationException("Set ConnectionStrings__Default.");
builder.Services.AddDbContext<PharmaSmartDbContext>(o => o.UseMySql(cs, new MySqlServerVersion(new Version(8, 4, 0))));
builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies();
builder.Services.AddIdentityCore<User>(o => o.Password.RequiredLength = 10)
    .AddUserStore<UserStore>().AddSignInManager().AddClaimsPrincipalFactory<ClaimsFactory>();
builder.Services.ConfigureApplicationCookie(o =>
{
    o.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    o.SlidingExpiration = true;
    o.LoginPath = "/Account/Login";
    o.AccessDeniedPath = "/Account/AccessDenied";
});
builder.Services.AddControllersWithViews(o => o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.AddPolicy("login", h => RateLimitPartition.GetFixedWindowLimiter(h.Connection.RemoteIpAddress?.ToString() ?? "?",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(5) }));
});
var app = builder.Build();

// Seed only when run normally, after the migration exists
if (!EF.IsDesignTime)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PharmaSmartDbContext>();
    await db.Database.MigrateAsync();
    foreach (var name in new[] { "Admin", "Pharmacist", "Cashier", "InventoryManager" })
        if (!await db.Roles.AnyAsync(r => r.RoleName == name)) db.Roles.Add(new Role { RoleName = name });
    await db.SaveChangesAsync();
    var email = app.Configuration["ADMIN_EMAIL"]?.Trim();
    var password = app.Configuration["ADMIN_PASSWORD"];
    if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password))
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var admin = await db.Users.FirstOrDefaultAsync(u => u.Email.ToUpper() == email.ToUpper());

        if (admin is null)
        {
            admin = new User { FullName = "Administrator", Email = email, Status = "Active", CreatedAt = DateTime.UtcNow };
            var created = await users.CreateAsync(admin, password);
            if (!created.Succeeded)
                throw new InvalidOperationException(string.Join(" ", created.Errors.Select(e => e.Description)));
        }
        else
        {
            admin.Status = "Active";
            await db.SaveChangesAsync();
        }

        var adminRole = await db.Roles.SingleAsync(r => r.RoleName == "Admin");
        if (!await db.UserRoles.AnyAsync(x => x.UserId == admin.Id && x.RoleId == adminRole.Id))
            db.UserRoles.Add(new UserRole { UserId = admin.Id, RoleId = adminRole.Id });

        if (app.Environment.IsDevelopment())
        {
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
            admin.Password = hasher.HashPassword(admin, password);
        }

        await db.SaveChangesAsync();
        await tx.CommitAsync();
    }

    if (!await db.Categories.AnyAsync())
    {
        db.Categories.AddRange(
            new Category { CategoryName = "Tablets", Status = "Active" },
            new Category { CategoryName = "Capsules", Status = "Active" },
            new Category { CategoryName = "Syrups", Status = "Active" },
            new Category { CategoryName = "Injections", Status = "Active" },
            new Category { CategoryName = "Topicals", Status = "Active" });
    }

    if (!await db.Manufacturers.AnyAsync())
    {
        db.Manufacturers.AddRange(
            new Manufacturer { ManufacturerName = "Generic Pharmaceuticals" },
            new Manufacturer { ManufacturerName = "HealthCare Labs" });
    }

    await db.SaveChangesAsync();

    if (args.Contains("--seed-demo-catalog", StringComparer.OrdinalIgnoreCase))
    {
        await DemoCatalogSeeder.SeedAsync(db);
        Console.WriteLine("Demo medicine catalog data is ready.");
        return;
    }
}
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Medicine}/{action=Index}/{id?}");
app.Run();
