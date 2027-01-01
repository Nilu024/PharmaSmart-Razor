using Microsoft.AspNetCore.Mvc;
using PharmaSmart.Web.Services;

namespace PharmaSmart.Web.Controllers;

public class ExpiryController(IExpiryService expiry) : Controller
{
    public async Task<IActionResult> Index()
    {
        var expiring = await expiry.GetExpiringSoonAsync();
        var expired = await expiry.GetExpiredAsync();
        return View((expiring, expired));
    }

    public async Task<IActionResult> Actions() => View(await expiry.GetActionsAsync());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RecordAction(int batchId, string actionType, string? remarks)
    {
        try
        {
            await expiry.RecordActionAsync(batchId, actionType, remarks);
            TempData["Success"] = $"{actionType} action recorded.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
