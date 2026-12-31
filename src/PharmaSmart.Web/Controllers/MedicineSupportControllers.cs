using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PharmaSmart.Core.Entities;
using PharmaSmart.Infrastructure;
using PharmaSmart.Web.Models;

namespace PharmaSmart.Web.Controllers;

[Authorize]
[Route("[controller]/[action]/{id?}")]
public class CategoryController(PharmaSmartDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
        => View(await db.Categories.AsNoTracking().OrderBy(x => x.CategoryName).ToListAsync());

    [Authorize(Roles = "Admin,InventoryManager")]
    [HttpGet]
    public IActionResult Create() => View(new CategoryViewModel());

    [Authorize(Roles = "Admin,InventoryManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryViewModel model)
    {
        if (await db.Categories.AnyAsync(x => x.CategoryName.ToUpper() == model.CategoryName.Trim().ToUpper()))
            ModelState.AddModelError(nameof(model.CategoryName), "A category with this name already exists.");
        if (!ModelState.IsValid) return View(model);

        db.Categories.Add(new Category { CategoryName = model.CategoryName.Trim(), Description = model.Description?.Trim(), Status = model.Status });
        await db.SaveChangesAsync();
        TempData["Success"] = "Category created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,InventoryManager")]
    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var item = await db.Categories.FindAsync(id);
        return item is null ? NotFound() : View(new CategoryViewModel { Id = item.Id, CategoryName = item.CategoryName, Description = item.Description, Status = item.Status });
    }

    [Authorize(Roles = "Admin,InventoryManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryViewModel model)
    {
        var item = await db.Categories.FindAsync(model.Id);
        if (item is null) return NotFound();
        if (await db.Categories.AnyAsync(x => x.Id != model.Id && x.CategoryName.ToUpper() == model.CategoryName.Trim().ToUpper()))
            ModelState.AddModelError(nameof(model.CategoryName), "A category with this name already exists.");
        if (!ModelState.IsValid) return View(model);

        item.CategoryName = model.CategoryName.Trim();
        item.Description = model.Description?.Trim();
        item.Status = model.Status;
        await db.SaveChangesAsync();
        TempData["Success"] = "Category updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        var item = await db.Categories.FindAsync(id);
        if (item is null) return NotFound();
        if (await db.Medicines.AnyAsync(x => x.CategoryId == id))
        {
            TempData["Error"] = "Category cannot be deleted because medicines use it. Deactivate it instead.";
            return RedirectToAction(nameof(Index));
        }
        db.Categories.Remove(item);
        await db.SaveChangesAsync();
        TempData["Success"] = "Category deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}

[Authorize]
[Route("[controller]/[action]/{id?}")]
public class ManufacturerController(PharmaSmartDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index() => View(await db.Manufacturers.AsNoTracking().OrderBy(x => x.ManufacturerName).ToListAsync());

    [Authorize(Roles = "Admin,InventoryManager")]
    [HttpGet]
    public IActionResult Create() => View(new ManufacturerViewModel());

    [Authorize(Roles = "Admin,InventoryManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ManufacturerViewModel model)
    {
        if (await db.Manufacturers.AnyAsync(x => x.ManufacturerName.ToUpper() == model.ManufacturerName.Trim().ToUpper()))
            ModelState.AddModelError(nameof(model.ManufacturerName), "A manufacturer with this name already exists.");
        if (!ModelState.IsValid) return View(model);

        db.Manufacturers.Add(new Manufacturer { ManufacturerName = model.ManufacturerName.Trim(), ContactNumber = model.ContactNumber?.Trim(), Email = model.Email?.Trim(), Address = model.Address?.Trim() });
        await db.SaveChangesAsync();
        TempData["Success"] = "Manufacturer created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,InventoryManager")]
    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var item = await db.Manufacturers.FindAsync(id);
        return item is null ? NotFound() : View(new ManufacturerViewModel { Id = item.Id, ManufacturerName = item.ManufacturerName, ContactNumber = item.ContactNumber, Email = item.Email, Address = item.Address });
    }

    [Authorize(Roles = "Admin,InventoryManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ManufacturerViewModel model)
    {
        var item = await db.Manufacturers.FindAsync(model.Id);
        if (item is null) return NotFound();
        if (await db.Manufacturers.AnyAsync(x => x.Id != model.Id && x.ManufacturerName.ToUpper() == model.ManufacturerName.Trim().ToUpper()))
            ModelState.AddModelError(nameof(model.ManufacturerName), "A manufacturer with this name already exists.");
        if (!ModelState.IsValid) return View(model);

        item.ManufacturerName = model.ManufacturerName.Trim(); item.ContactNumber = model.ContactNumber?.Trim(); item.Email = model.Email?.Trim(); item.Address = model.Address?.Trim();
        await db.SaveChangesAsync();
        TempData["Success"] = "Manufacturer updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        var item = await db.Manufacturers.FindAsync(id);
        if (item is null) return NotFound();
        if (await db.Medicines.AnyAsync(x => x.ManufacturerId == id))
        {
            TempData["Error"] = "Manufacturer cannot be deleted because medicines use it.";
            return RedirectToAction(nameof(Index));
        }
        db.Manufacturers.Remove(item); await db.SaveChangesAsync();
        TempData["Success"] = "Manufacturer deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}

[Authorize]
[Route("[controller]/[action]/{id?}")]
public class ActiveIngredientController(PharmaSmartDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index() => View(await db.ActiveIngredients.AsNoTracking().OrderBy(x => x.IngredientName).ToListAsync());

    [Authorize(Roles = "Admin,InventoryManager")]
    [HttpGet]
    public IActionResult Create() => View(new ActiveIngredientViewModel());

    [Authorize(Roles = "Admin,InventoryManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ActiveIngredientViewModel model)
    {
        if (await db.ActiveIngredients.AnyAsync(x => x.IngredientName.ToUpper() == model.IngredientName.Trim().ToUpper()))
            ModelState.AddModelError(nameof(model.IngredientName), "An active ingredient with this name already exists.");
        if (!ModelState.IsValid) return View(model);
        db.ActiveIngredients.Add(new ActiveIngredient { IngredientName = model.IngredientName.Trim(), StandardName = model.StandardName.Trim(), Description = model.Description?.Trim() });
        await db.SaveChangesAsync(); TempData["Success"] = "Active ingredient created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,InventoryManager")]
    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var item = await db.ActiveIngredients.FindAsync(id);
        return item is null ? NotFound() : View(new ActiveIngredientViewModel { Id = item.Id, IngredientName = item.IngredientName, StandardName = item.StandardName, Description = item.Description });
    }

    [Authorize(Roles = "Admin,InventoryManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ActiveIngredientViewModel model)
    {
        var item = await db.ActiveIngredients.FindAsync(model.Id);
        if (item is null) return NotFound();
        if (await db.ActiveIngredients.AnyAsync(x => x.Id != model.Id && x.IngredientName.ToUpper() == model.IngredientName.Trim().ToUpper()))
            ModelState.AddModelError(nameof(model.IngredientName), "An active ingredient with this name already exists.");
        if (!ModelState.IsValid) return View(model);
        item.IngredientName = model.IngredientName.Trim(); item.StandardName = model.StandardName.Trim(); item.Description = model.Description?.Trim();
        await db.SaveChangesAsync(); TempData["Success"] = "Active ingredient updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        var item = await db.ActiveIngredients.FindAsync(id);
        if (item is null) return NotFound();
        if (await db.MedicineIngredients.AnyAsync(x => x.IngredientId == id))
        {
            TempData["Error"] = "Active ingredient cannot be deleted because medicines use it.";
            return RedirectToAction(nameof(Index));
        }
        db.ActiveIngredients.Remove(item); await db.SaveChangesAsync(); TempData["Success"] = "Active ingredient deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
