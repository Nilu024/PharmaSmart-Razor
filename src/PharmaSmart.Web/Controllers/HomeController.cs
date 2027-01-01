using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaSmart.Web.Data;
using PharmaSmart.Web.Services;
using PharmaSmart.Web.ViewModels;

namespace PharmaSmart.Web.Controllers;

public class HomeController(PharmaSmartDbContext db, IInventoryService inventory, IExpiryService expiry) : Controller
{
    public async Task<IActionResult> Index()
    {
        var expiring = await expiry.GetExpiringSoonAsync();
        var expired = await expiry.GetExpiredAsync();
        var low = await inventory.GetLowStockAsync();

        var model = new DashboardViewModel
        {
            MedicineCount = await db.Medicines.CountAsync(),
            BatchCount = await db.MedicineBatches.CountAsync(),
            LowStockCount = low.Count,
            ExpiringSoonCount = expiring.Count,
            ExpiredBatchCount = expired.Count,
            ValueAtRisk = expiring.Concat(expired).Sum(b => b.AvailableQuantity * b.UnitCost)
        };
        return View(model);
    }
}
