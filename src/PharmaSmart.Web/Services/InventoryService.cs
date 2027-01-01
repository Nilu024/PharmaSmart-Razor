using Microsoft.EntityFrameworkCore;
using PharmaSmart.Web.Data;
using PharmaSmart.Web.Models;
using PharmaSmart.Web.ViewModels;

namespace PharmaSmart.Web.Services;

public class InventoryService(PharmaSmartDbContext db) : IInventoryService
{
    private const int LowStockThreshold = 10;

    public Task<List<MedicineBatch>> GetBatchesAsync() =>
        db.MedicineBatches.Include(b => b.Medicine)
            .OrderBy(b => b.ExpiryDate).ToListAsync();

    public Task<List<Medicine>> GetMedicinesAsync() =>
        db.Medicines.Where(m => m.IsActive).OrderBy(m => m.Name).ToListAsync();

    public Task<List<MedicineBatch>> GetLowStockAsync() =>
        db.MedicineBatches.Include(b => b.Medicine)
            .Where(b => b.AvailableQuantity <= LowStockThreshold && b.Status == "ACTIVE")
            .OrderBy(b => b.AvailableQuantity).ToListAsync();

    public Task<List<StockMovement>> GetMovementsAsync() =>
        db.StockMovements.Include(m => m.MedicineBatch)
            .ThenInclude(b => b!.Medicine)
            .OrderByDescending(m => m.CreatedAt).Take(100).ToListAsync();

    public async Task AddBatchAsync(AddBatchViewModel model)
    {
        if (model.ExpiryDate.Date < DateTime.Today)
            throw new InvalidOperationException("Expiry date cannot be in the past.");

        bool duplicate = await db.MedicineBatches.AnyAsync(b =>
            b.MedicineId == model.MedicineId && b.BatchNumber == model.BatchNumber);
        if (duplicate)
            throw new InvalidOperationException("This batch number already exists for the selected medicine.");

        var batch = new MedicineBatch
        {
            MedicineId = model.MedicineId,
            BatchNumber = model.BatchNumber.Trim(),
            ManufacturingDate = model.ManufacturingDate,
            ExpiryDate = model.ExpiryDate.Date,
            AvailableQuantity = model.AvailableQuantity,
            UnitCost = model.UnitCost,
            Status = "ACTIVE"
        };

        db.MedicineBatches.Add(batch);
        if (model.AvailableQuantity > 0)
        {
            db.StockMovements.Add(new StockMovement
            {
                MedicineBatch = batch,
                MovementType = "IN",
                Quantity = model.AvailableQuantity,
                Remarks = "Opening stock"
            });
        }
        await db.SaveChangesAsync();
    }

    public async Task<bool> UpdateStockAsync(StockUpdateViewModel model)
    {
        var batch = await db.MedicineBatches.FirstOrDefaultAsync(b => b.Id == model.BatchId);
        if (batch is null || batch.Status != "ACTIVE") return false;

        if (model.MovementType == "OUT" && model.Quantity > batch.AvailableQuantity)
            throw new InvalidOperationException("Issue quantity cannot be greater than available stock.");

        if (model.MovementType == "IN")
            batch.AvailableQuantity += model.Quantity;
        else if (model.MovementType == "OUT")
            batch.AvailableQuantity -= model.Quantity;
        else
            throw new InvalidOperationException("Select a valid stock movement.");

        db.StockMovements.Add(new StockMovement
        {
            MedicineBatchId = batch.Id,
            MovementType = model.MovementType,
            Quantity = model.Quantity,
            Remarks = model.Remarks
        });

        await db.SaveChangesAsync();
        return true;
    }
}
