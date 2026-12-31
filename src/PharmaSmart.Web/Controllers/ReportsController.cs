using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaSmart.Infrastructure;
using PharmaSmart.Web.Models;

namespace PharmaSmart.Web.Controllers;

[Authorize]
public class ReportsController(PharmaSmartDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? type = "inventory", int days = 30)
    {
        var model = await BuildReport(type, days);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Export(string? type = "inventory", int days = 30)
    {
        var model = await BuildReport(type, days);
        var csv = new StringBuilder();

        switch (model.Type)
        {
            case "low-stock":
                csv.AppendLine("Medicine,Brand,On hand,Reorder level,Shortfall");
                foreach (var row in model.LowStock)
                    csv.AppendLine(string.Join(",", Csv(row.MedicineName), Csv(row.BrandName),
                        Number(row.Quantity), Number(row.ReorderLevel), Number(row.Shortfall)));
                break;
            case "expiry":
                csv.AppendLine("Medicine,Batch,Expiry date,Days remaining,Quantity,Value at cost,Status");
                foreach (var row in model.Expiry)
                    csv.AppendLine(string.Join(",", Csv(row.MedicineName), Csv(row.BatchNumber),
                        Csv(row.ExpiryDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
                        row.DaysRemaining.ToString(CultureInfo.InvariantCulture), Number(row.Quantity),
                        Number(row.ValueAtCost), Csv(row.Status)));
                break;
            default:
                csv.AppendLine("Medicine,Brand,Category,Active batches,On hand,Value at cost");
                foreach (var row in model.Inventory)
                    csv.AppendLine(string.Join(",", Csv(row.MedicineName), Csv(row.BrandName),
                        Csv(row.CategoryName), row.BatchCount.ToString(CultureInfo.InvariantCulture),
                        Number(row.Quantity), Number(row.Value)));
                break;
        }

        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
        return File(bytes, "text/csv; charset=utf-8",
            $"pharmasmart-{model.Type}-{DateTime.Today:yyyyMMdd}.csv");
    }

    private async Task<ReportsViewModel> BuildReport(string? type, int days)
    {
        type = type?.Trim().ToLowerInvariant();
        if (type is not ("inventory" or "low-stock" or "expiry"))
            type = "inventory";

        days = Math.Clamp(days, 1, 365);
        var today = DateOnly.FromDateTime(DateTime.Today);
        var usableBatches = db.MedicineBatches.AsNoTracking()
            .Where(x => x.Status == "Active" && x.ExpiryDate > today && x.AvailableQuantity > 0);

        var aggregates = await usableBatches
            .GroupBy(x => x.MedicineId)
            .Select(group => new StockAggregate
            {
                MedicineId = group.Key,
                BatchCount = group.Count(),
                Quantity = group.Sum(x => x.AvailableQuantity),
                Value = group.Sum(x => x.AvailableQuantity * x.PurchasePrice)
            })
            .ToListAsync();
        var aggregateByMedicine = aggregates.ToDictionary(x => x.MedicineId);

        var model = new ReportsViewModel
        {
            Type = type,
            Days = days,
            TotalQuantity = aggregates.Sum(x => x.Quantity),
            InventoryValue = aggregates.Sum(x => x.Value)
        };

        if (type == "inventory")
        {
            var medicines = await db.Medicines.AsNoTracking()
                .Include(x => x.Category)
                .OrderBy(x => x.MedicineName)
                .ToListAsync();

            model.MedicineCount = medicines.Count;
            model.Inventory = medicines.Select(medicine =>
            {
                aggregateByMedicine.TryGetValue(medicine.Id, out var stock);
                return new InventoryReportRow
                {
                    MedicineId = medicine.Id,
                    MedicineName = medicine.MedicineName,
                    BrandName = medicine.BrandName,
                    CategoryName = medicine.Category.CategoryName,
                    BatchCount = stock?.BatchCount ?? 0,
                    Quantity = stock?.Quantity ?? 0,
                    Value = stock?.Value ?? 0
                };
            }).ToList();
        }
        else if (type == "low-stock")
        {
            var medicines = await db.Medicines.AsNoTracking()
                .Where(x => x.Status == "Active")
                .OrderBy(x => x.MedicineName)
                .ToListAsync();

            model.LowStock = medicines.Select(medicine =>
            {
                aggregateByMedicine.TryGetValue(medicine.Id, out var stock);
                return new LowStockReportRow
                {
                    MedicineId = medicine.Id,
                    MedicineName = medicine.MedicineName,
                    BrandName = medicine.BrandName,
                    Quantity = stock?.Quantity ?? 0,
                    ReorderLevel = medicine.ReorderLevel
                };
            }).Where(row => row.Quantity < row.ReorderLevel).ToList();
            model.LowStockCount = model.LowStock.Count;
        }
        else
        {
            var until = today.AddDays(days);
            var batches = await db.MedicineBatches.AsNoTracking()
                .Include(x => x.Medicine)
                .Where(x => x.AvailableQuantity > 0 && x.ExpiryDate <= until)
                .OrderBy(x => x.ExpiryDate)
                .ThenBy(x => x.Medicine.MedicineName)
                .ToListAsync();

            model.Expiry = batches.Select(batch => new ExpiryReportRow
            {
                BatchId = batch.Id,
                MedicineName = batch.Medicine.MedicineName,
                BatchNumber = batch.BatchNumber,
                ExpiryDate = batch.ExpiryDate,
                DaysRemaining = batch.ExpiryDate.DayNumber - today.DayNumber,
                Quantity = batch.AvailableQuantity,
                ValueAtCost = batch.AvailableQuantity * batch.PurchasePrice,
                Status = batch.ExpiryDate <= today ? "Expired" : "Expiring"
            }).ToList();
            model.ExpiredBatchCount = model.Expiry.Count(x => x.DaysRemaining <= 0);
            model.ExpiringBatchCount = model.Expiry.Count(x => x.DaysRemaining > 0);
        }

        return model;
    }

    private static string Csv(string value) => $"\"{value.Replace("\"", "\"\"")}\"";
    private static string Number(decimal value) => value.ToString("0.###", CultureInfo.InvariantCulture);

    private sealed class StockAggregate
    {
        public long MedicineId { get; init; }
        public int BatchCount { get; init; }
        public decimal Quantity { get; init; }
        public decimal Value { get; init; }
    }
}
