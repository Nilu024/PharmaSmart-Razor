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
builder.Services.ConfigureApplicationCookie(o => { o.ExpireTimeSpan = TimeSpan.FromMinutes(30); o.LoginPath = "/Account/Login"; o.AccessDeniedPath = "/Account/Login"; });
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
    var email = app.Configuration["ADMIN_EMAIL"]; var password = app.Configuration["ADMIN_PASSWORD"];
    if (!await db.Users.AnyAsync() && email is not null && password is not null)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var admin = new User { FullName = "Administrator", Email = email, Status = "Active", CreatedAt = DateTime.UtcNow };
        var res = await users.CreateAsync(admin, password);
        if (!res.Succeeded) throw new InvalidOperationException(string.Join(" ", res.Errors.Select(e => e.Description)));
        db.UserRoles.Add(new UserRole { UserId = admin.Id, RoleId = (await db.Roles.SingleAsync(r => r.RoleName == "Admin")).Id });
        await db.SaveChangesAsync();
        await tx.CommitAsync();
    }
}
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Account/Login"); app.UseHsts(); }
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();
