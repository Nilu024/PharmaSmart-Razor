using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PharmaSmart.Web.Services;
using PharmaSmart.Web.ViewModels;

namespace PharmaSmart.Web.Controllers;

public class InventoryController(IInventoryService inventory) : Controller
{
    public async Task<IActionResult> Index() => View(await inventory.GetBatchesAsync());

    public async Task<IActionResult> LowStock() => View(await inventory.GetLowStockAsync());

    public async Task<IActionResult> Movements() => View(await inventory.GetMovementsAsync());

    [HttpGet]
    public async Task<IActionResult> AddBatch()
    {
        var model = new AddBatchViewModel();
        await PopulateMedicines(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddBatch(AddBatchViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateMedicines(model);
            return View(model);
        }

        try
        {
            await inventory.AddBatchAsync(model);
            TempData["Success"] = "Medicine batch added successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            await PopulateMedicines(model);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> UpdateStock(int id)
    {
        var batches = await inventory.GetBatchesAsync();
        var batch = batches.FirstOrDefault(b => b.Id == id);
        if (batch is null) return NotFound();

        return View(new StockUpdateViewModel
        {
            BatchId = batch.Id,
            BatchNumber = batch.BatchNumber,
            MedicineName = batch.Medicine?.Name ?? "",
            CurrentQuantity = batch.AvailableQuantity
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStock(StockUpdateViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            if (!await inventory.UpdateStockAsync(model)) return NotFound();
            TempData["Success"] = "Stock updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }

    private async Task PopulateMedicines(AddBatchViewModel model)
    {
        model.Medicines = (await inventory.GetMedicinesAsync())
            .Select(m => new SelectListItem(m.Name + " (" + m.Code + ")", m.Id.ToString()));
    }
}
