using PharmaSmart.Web.Models;
using PharmaSmart.Web.ViewModels;

namespace PharmaSmart.Web.Services;

public interface IInventoryService
{
    Task<List<MedicineBatch>> GetBatchesAsync();
    Task<List<Medicine>> GetMedicinesAsync();
    Task<List<MedicineBatch>> GetLowStockAsync();
    Task<List<StockMovement>> GetMovementsAsync();
    Task AddBatchAsync(AddBatchViewModel model);
    Task<bool> UpdateStockAsync(StockUpdateViewModel model);
}
