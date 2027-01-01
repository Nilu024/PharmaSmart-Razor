using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using PharmaSmart.Core.Entities;
using PharmaSmart.Infrastructure;
namespace PharmaSmart.Web.Controllers;

public class AccountController(SignInManager<User> signIn) : Controller
{
    [HttpGet] public IActionResult Login() => View();

    [HttpPost, EnableRateLimiting("login")]
    public async Task<IActionResult> Login(string email, string password)
    {
        if (ModelState.IsValid && (await signIn.PasswordSignInAsync(email, password, false, false)).Succeeded)
            return RedirectToAction("Index", "Home");
        ModelState.AddModelError("", "Invalid email or password.");
        return View();
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> Logout() { await signIn.SignOutAsync(); return RedirectToAction(nameof(Login)); }
}

[Authorize]
public class HomeController(PharmaSmartDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var soon = today.AddDays(30);
        return View(new Dictionary<string, int>
        {
            ["Medicines"] = await db.Medicines.CountAsync(),
            ["Batches expiring in 30 days"] = await db.MedicineBatches.CountAsync(b => b.AvailableQuantity > 0 && b.ExpiryDate > today && b.ExpiryDate <= soon),
            ["Expired batches in stock"] = await db.MedicineBatches.CountAsync(b => b.AvailableQuantity > 0 && b.ExpiryDate <= today)
        });
    }
}
