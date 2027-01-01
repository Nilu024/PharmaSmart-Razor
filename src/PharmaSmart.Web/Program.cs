using Microsoft.EntityFrameworkCore;
using PharmaSmart.Web.Data;
using PharmaSmart.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("PharmaSmart")
    ?? throw new InvalidOperationException("Connection string 'PharmaSmart' was not found.");

builder.Services.AddDbContext<PharmaSmartDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<IExpiryService, ExpiryService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
