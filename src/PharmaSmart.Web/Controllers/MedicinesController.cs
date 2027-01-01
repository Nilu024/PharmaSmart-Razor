using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaSmart.Web.Data;
using PharmaSmart.Web.Models;

namespace PharmaSmart.Web.Controllers;

public class MedicinesController(PharmaSmartDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.Medicines.OrderBy(m => m.Name).ToListAsync());

    [HttpGet]
    public IActionResult Create() => View(new Medicine());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Medicine model)
    {
        if (!ModelState.IsValid) return View(model);

        bool codeExists = await db.Medicines.AnyAsync(m => m.Code == model.Code);
        if (codeExists)
        {
            ModelState.AddModelError(nameof(model.Code), "This medicine code already exists.");
            return View(model);
        }

        model.Code = model.Code.Trim().ToUpperInvariant();
        model.Name = model.Name.Trim();
        db.Medicines.Add(model);
        await db.SaveChangesAsync();
        TempData["Success"] = "Medicine added successfully. You can now add its batch.";
        return RedirectToAction(nameof(Index));
    }
}
