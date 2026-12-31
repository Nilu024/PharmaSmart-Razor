using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PharmaSmart.Core.Entities;
using PharmaSmart.Infrastructure;
using PharmaSmart.Web.Models;

namespace PharmaSmart.Web.Controllers;

[Authorize]
public class MedicineBatchController(PharmaSmartDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(long? medicineId, string? status)
    {
        var query = db.MedicineBatches.AsNoTracking().Include(x => x.Medicine).AsQueryable();
        if (medicineId.HasValue) query = query.Where(x => x.MedicineId == medicineId.Value);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(x => x.Status == status);

        var items = await query.OrderBy(x => x.ExpiryDate).ThenBy(x => x.BatchNumber).ToListAsync();
        await PrepareMedicineOptions(medicineId);
        ViewBag.Status = status ?? "";
        return View(items);
    }

    [Authorize(Roles = "Admin,InventoryManager")]
    [HttpGet]
    public async Task<IActionResult> Create(long? medicineId)
    {
        await PrepareMedicineOptions(medicineId);
        await PrepareStatusOptions("Active");
        return View(new MedicineBatchViewModel { MedicineId = medicineId ?? 0 });
    }

    [Authorize(Roles = "Admin,InventoryManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MedicineBatchViewModel model)
    {
        await ValidateModel(model);
        if (!ModelState.IsValid)
        {
            await PrepareMedicineOptions(model.MedicineId); await PrepareStatusOptions(model.Status);
            return View(model);
        }

        db.MedicineBatches.Add(new MedicineBatch
        {
            MedicineId = model.MedicineId,
            BatchNumber = model.BatchNumber.Trim(),
            ManufacturingDate = model.ManufacturingDate.HasValue ? DateOnly.FromDateTime(model.ManufacturingDate.Value) : null,
            ExpiryDate = DateOnly.FromDateTime(model.ExpiryDate),
            PurchasePrice = model.PurchasePrice,
            Mrp = model.Mrp,
            SellingPrice = model.SellingPrice,
            AvailableQuantity = model.AvailableQuantity,
            ReservedQuantity = model.ReservedQuantity,
            Version = 1,
            Status = model.Status
        });
        await db.SaveChangesAsync();
        TempData["Success"] = "Medicine batch created successfully.";
        return RedirectToAction(nameof(Index), new { medicineId = model.MedicineId });
    }

    [Authorize(Roles = "Admin,InventoryManager")]
    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var item = await db.MedicineBatches.FindAsync(id);
        if (item is null) return NotFound();

        var model = new MedicineBatchViewModel
        {
            Id = item.Id, MedicineId = item.MedicineId, BatchNumber = item.BatchNumber,
            ManufacturingDate = item.ManufacturingDate.HasValue ? item.ManufacturingDate.Value.ToDateTime(TimeOnly.MinValue) : null,
            ExpiryDate = item.ExpiryDate.ToDateTime(TimeOnly.MinValue), PurchasePrice = item.PurchasePrice,
            Mrp = item.Mrp, SellingPrice = item.SellingPrice, AvailableQuantity = item.AvailableQuantity,
            ReservedQuantity = item.ReservedQuantity, Status = item.Status
        };
        await PrepareMedicineOptions(model.MedicineId); await PrepareStatusOptions(model.Status);
        return View(model);
    }

    [Authorize(Roles = "Admin,InventoryManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(MedicineBatchViewModel model)
    {
        var item = await db.MedicineBatches.FindAsync(model.Id);
        if (item is null) return NotFound();
        await ValidateModel(model);
        if (!ModelState.IsValid)
        {
            await PrepareMedicineOptions(model.MedicineId); await PrepareStatusOptions(model.Status);
            return View(model);
        }

        item.MedicineId = model.MedicineId;
        item.BatchNumber = model.BatchNumber.Trim();
        item.ManufacturingDate = model.ManufacturingDate.HasValue ? DateOnly.FromDateTime(model.ManufacturingDate.Value) : null;
        item.ExpiryDate = DateOnly.FromDateTime(model.ExpiryDate);
        item.PurchasePrice = model.PurchasePrice;
        item.Mrp = model.Mrp;
        item.SellingPrice = model.SellingPrice;
        item.AvailableQuantity = model.AvailableQuantity;
        item.ReservedQuantity = model.ReservedQuantity;
        item.Status = model.Status;
        await db.SaveChangesAsync();
        TempData["Success"] = "Medicine batch updated successfully.";
        return RedirectToAction(nameof(Index), new { medicineId = model.MedicineId });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        var item = await db.MedicineBatches.FindAsync(id);
        if (item is null) return NotFound();
        if (await db.StockMovements.AnyAsync(x => x.BatchId == id) || await db.SaleItems.AnyAsync(x => x.BatchId == id))
        {
            TempData["Error"] = "Batch cannot be deleted because it has linked inventory or sales records.";
            return RedirectToAction(nameof(Index), new { medicineId = item.MedicineId });
        }
        db.MedicineBatches.Remove(item); await db.SaveChangesAsync();
        TempData["Success"] = "Medicine batch deleted successfully.";
        return RedirectToAction(nameof(Index), new { medicineId = item.MedicineId });
    }

    private async Task ValidateModel(MedicineBatchViewModel model)
    {
        if (!await db.Medicines.AnyAsync(x => x.Id == model.MedicineId && x.Status == "Active"))
            ModelState.AddModelError(nameof(model.MedicineId), "Select an active medicine.");

        if (await db.MedicineBatches.AnyAsync(x => x.Id != model.Id && x.MedicineId == model.MedicineId && x.BatchNumber.ToUpper() == model.BatchNumber.Trim().ToUpper()))
            ModelState.AddModelError(nameof(model.BatchNumber), "This batch number already exists for the selected medicine.");

        if (model.ManufacturingDate.HasValue && model.ManufacturingDate.Value.Date > model.ExpiryDate.Date)
            ModelState.AddModelError(nameof(model.ExpiryDate), "Expiry date must be later than the manufacturing date.");

        if (model.ReservedQuantity > model.AvailableQuantity)
            ModelState.AddModelError(nameof(model.ReservedQuantity), "Reserved quantity cannot exceed available quantity.");

        if (model.SellingPrice > 0 && model.SellingPrice < model.PurchasePrice)
            ModelState.AddModelError(nameof(model.SellingPrice), "Selling price cannot be lower than purchase price.");
    }

    private async Task PrepareMedicineOptions(long? selected)
    {
        ViewBag.Medicines = new SelectList(await db.Medicines.AsNoTracking().Where(x => x.Status == "Active").OrderBy(x => x.MedicineName).ToListAsync(), "Id", "MedicineName", selected);
    }

    private Task PrepareStatusOptions(string? selected)
    {
        ViewBag.Statuses = new SelectList(new[] { "Active", "Inactive", "Expired", "Recalled" }, selected);
        return Task.CompletedTask;
    }
}
