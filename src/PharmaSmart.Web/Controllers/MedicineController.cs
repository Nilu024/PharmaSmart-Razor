using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PharmaSmart.Core.Entities;
using PharmaSmart.Infrastructure;
using PharmaSmart.Web.Models;

namespace PharmaSmart.Web.Controllers;

[Authorize]
public class MedicineController(PharmaSmartDbContext db) : Controller
{
    private static readonly string[] PrescriptionCategories = ["OTC", "Prescription", "Restricted"];
    private static readonly string[] Statuses = ["Active", "Inactive"];

    [HttpGet]
    public async Task<IActionResult> Index(string? search, string? status, int page = 1)
    {
        page = Math.Max(1, page);
        const int pageSize = 10;

        var query = db.Medicines
            .AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.Manufacturer)
            .AsQueryable();

        search = search?.Trim();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.MedicineName.Contains(search) ||
                x.BrandName.Contains(search) ||
                x.HsnCode.Contains(search) ||
                x.Category.CategoryName.Contains(search) ||
                x.Manufacturer.ManufacturerName.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(status) && Statuses.Contains(status))
            query = query.Where(x => x.Status == status);

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        page = Math.Min(page, totalPages);

        var items = await query
            .OrderBy(x => x.MedicineName)
            .ThenBy(x => x.BrandName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new MedicineListItem
            {
                Id = x.Id,
                MedicineName = x.MedicineName,
                BrandName = x.BrandName,
                CategoryName = x.Category.CategoryName,
                ManufacturerName = x.Manufacturer.ManufacturerName,
                Strength = x.Strength,
                DosageForm = x.DosageForm,
                HsnCode = x.HsnCode,
                GstRate = x.GstRate,
                Status = x.Status
            })
            .ToListAsync();

        return View(new MedicineListViewModel
        {
            Items = items,
            Search = search ?? "",
            Status = status ?? "",
            Page = page,
            TotalPages = totalPages,
            TotalCount = totalCount
        });
    }

    [HttpGet]
    public async Task<IActionResult> Details(long id)
    {
        var medicine = await db.Medicines
            .AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.Manufacturer)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (medicine is null) return NotFound();

        var ingredients = await db.MedicineIngredients
            .AsNoTracking()
            .Include(x => x.Ingredient)
            .Where(x => x.MedicineId == id)
            .ToListAsync();

        var units = await db.MedicineUnits
            .AsNoTracking()
            .Where(x => x.MedicineId == id)
            .ToListAsync();

        var batches = await db.MedicineBatches
            .AsNoTracking()
            .Where(x => x.MedicineId == id)
            .OrderBy(x => x.ExpiryDate)
            .ThenBy(x => x.BatchNumber)
            .ToListAsync();

        ViewBag.Ingredients = ingredients;
        ViewBag.Units = units;
        ViewBag.Batches = batches;
        return View(medicine);
    }

    [Authorize(Roles = "Admin,InventoryManager")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PrepareOptions();
        return View(new MedicineFormViewModel());
    }

    [Authorize(Roles = "Admin,InventoryManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MedicineFormViewModel model)
    {
        await ValidateReferences(model);
        if (await MedicineExists(model))
            ModelState.AddModelError("", "A medicine with the same name, brand, strength, dosage form, and manufacturer already exists.");

        if (!ModelState.IsValid)
        {
            await PrepareOptions(model.CategoryId, model.ManufacturerId);
            return View(model);
        }

        var medicine = new Medicine
        {
            MedicineName = model.MedicineName.Trim(),
            BrandName = model.BrandName.Trim(),
            CategoryId = model.CategoryId,
            ManufacturerId = model.ManufacturerId,
            DosageForm = model.DosageForm.Trim(),
            Strength = model.Strength.Trim(),
            PrescriptionCategory = model.PrescriptionCategory,
            HsnCode = model.HsnCode.Trim(),
            GstRate = model.GstRate,
            PackSize = model.PackSize,
            ReorderLevel = model.ReorderLevel,
            Status = model.Status
        };
        db.Medicines.Add(medicine);

        await db.SaveChangesAsync();
        TempData["Success"] = "Medicine created successfully.";
        return RedirectToAction(nameof(Details), new { id = medicine.Id });
    }

    [Authorize(Roles = "Admin,InventoryManager")]
    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var medicine = await db.Medicines.FindAsync(id);
        if (medicine is null) return NotFound();

        var model = new MedicineFormViewModel
        {
            Id = medicine.Id,
            MedicineName = medicine.MedicineName,
            BrandName = medicine.BrandName,
            CategoryId = medicine.CategoryId,
            ManufacturerId = medicine.ManufacturerId,
            DosageForm = medicine.DosageForm,
            Strength = medicine.Strength,
            PrescriptionCategory = medicine.PrescriptionCategory,
            HsnCode = medicine.HsnCode,
            GstRate = medicine.GstRate,
            PackSize = medicine.PackSize,
            ReorderLevel = medicine.ReorderLevel,
            Status = medicine.Status
        };

        await PrepareOptions(model.CategoryId, model.ManufacturerId);
        return View(model);
    }

    [Authorize(Roles = "Admin,InventoryManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(MedicineFormViewModel model)
    {
        var medicine = await db.Medicines.FindAsync(model.Id);
        if (medicine is null) return NotFound();

        await ValidateReferences(model);
        if (await MedicineExists(model))
            ModelState.AddModelError("", "A medicine with the same name, brand, strength, dosage form, and manufacturer already exists.");

        if (!ModelState.IsValid)
        {
            await PrepareOptions(model.CategoryId, model.ManufacturerId);
            return View(model);
        }

        medicine.MedicineName = model.MedicineName.Trim();
        medicine.BrandName = model.BrandName.Trim();
        medicine.CategoryId = model.CategoryId;
        medicine.ManufacturerId = model.ManufacturerId;
        medicine.DosageForm = model.DosageForm.Trim();
        medicine.Strength = model.Strength.Trim();
        medicine.PrescriptionCategory = model.PrescriptionCategory;
        medicine.HsnCode = model.HsnCode.Trim();
        medicine.GstRate = model.GstRate;
        medicine.PackSize = model.PackSize;
        medicine.ReorderLevel = model.ReorderLevel;
        medicine.Status = model.Status;

        await db.SaveChangesAsync();
        TempData["Success"] = "Medicine updated successfully.";
        return RedirectToAction(nameof(Details), new { id = medicine.Id });
    }

    [Authorize(Roles = "Admin,InventoryManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(long id)
    {
        var medicine = await db.Medicines.FindAsync(id);
        if (medicine is null) return NotFound();

        medicine.Status = medicine.Status == "Active" ? "Inactive" : "Active";
        await db.SaveChangesAsync();
        TempData["Success"] = $"Medicine marked {medicine.Status.ToLowerInvariant()}.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        var medicine = await db.Medicines.FindAsync(id);
        if (medicine is null) return NotFound();

        var used = await db.MedicineBatches.AnyAsync(x => x.MedicineId == id)
            || await db.MedicineIngredients.AnyAsync(x => x.MedicineId == id)
            || await db.MedicineUnits.AnyAsync(x => x.MedicineId == id)
            || await db.PurchaseOrderItems.AnyAsync(x => x.MedicineId == id)
            || await db.SaleItems.AnyAsync(x => x.MedicineId == id)
            || await db.PrescriptionItems.AnyAsync(x => x.MedicineId == id);

        if (used)
        {
            TempData["Error"] = "This medicine cannot be deleted because it is referenced by inventory or transactions. Deactivate it instead.";
            return RedirectToAction(nameof(Details), new { id });
        }

        db.Medicines.Remove(medicine);
        await db.SaveChangesAsync();
        TempData["Success"] = "Medicine deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> MedicineExists(MedicineFormViewModel model)
    {
        var name = model.MedicineName.Trim();
        var brand = model.BrandName.Trim();
        var strength = model.Strength.Trim();
        var dosage = model.DosageForm.Trim();

        return await db.Medicines.AnyAsync(x =>
            x.Id != model.Id &&
            x.MedicineName == name &&
            x.BrandName == brand &&
            x.Strength == strength &&
            x.DosageForm == dosage &&
            x.ManufacturerId == model.ManufacturerId);
    }

    private async Task ValidateReferences(MedicineFormViewModel model)
    {
        if (!PrescriptionCategories.Contains(model.PrescriptionCategory))
            ModelState.AddModelError(nameof(model.PrescriptionCategory), "Select a valid prescription category.");

        if (!Statuses.Contains(model.Status))
            ModelState.AddModelError(nameof(model.Status), "Select a valid status.");

        if (!await db.Categories.AnyAsync(x => x.Id == model.CategoryId && x.Status == "Active"))
            ModelState.AddModelError(nameof(model.CategoryId), "Select an active category.");

        if (!await db.Manufacturers.AnyAsync(x => x.Id == model.ManufacturerId))
            ModelState.AddModelError(nameof(model.ManufacturerId), "Select a valid manufacturer.");

        if (model.GstRate != 0 && model.GstRate != 5 && model.GstRate != 12 && model.GstRate != 18 && model.GstRate != 28)
            ModelState.AddModelError(nameof(model.GstRate), "GST rate must be 0, 5, 12, 18, or 28 percent.");
    }

    private async Task PrepareOptions(long? categoryId = null, long? manufacturerId = null)
    {
        ViewBag.Categories = new SelectList(
            await db.Categories.AsNoTracking().Where(x => x.Status == "Active").OrderBy(x => x.CategoryName).ToListAsync(),
            "Id", "CategoryName", categoryId);

        ViewBag.Manufacturers = new SelectList(
            await db.Manufacturers.AsNoTracking().OrderBy(x => x.ManufacturerName).ToListAsync(),
            "Id", "ManufacturerName", manufacturerId);

        ViewBag.PrescriptionCategories = new SelectList(PrescriptionCategories, null);
        ViewBag.Statuses = new SelectList(Statuses, null);
    }
}
