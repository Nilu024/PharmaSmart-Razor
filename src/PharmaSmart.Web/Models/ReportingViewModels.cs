using PharmaSmart.Core.Entities;

namespace PharmaSmart.Web.Models;

public class ReportsViewModel
{
    public string Type { get; set; } = "inventory";
    public int Days { get; set; } = 30;
    public int MedicineCount { get; set; }
    public int LowStockCount { get; set; }
    public int ExpiredBatchCount { get; set; }
    public int ExpiringBatchCount { get; set; }
    public decimal TotalQuantity { get; set; }
    public decimal InventoryValue { get; set; }
    public IReadOnlyList<InventoryReportRow> Inventory { get; set; } = [];
    public IReadOnlyList<LowStockReportRow> LowStock { get; set; } = [];
    public IReadOnlyList<ExpiryReportRow> Expiry { get; set; } = [];
}

public class InventoryReportRow
{
    public long MedicineId { get; set; }
    public string MedicineName { get; set; } = "";
    public string BrandName { get; set; } = "";
    public string CategoryName { get; set; } = "";
    public int BatchCount { get; set; }
    public decimal Quantity { get; set; }
    public decimal Value { get; set; }
}

public class LowStockReportRow
{
    public long MedicineId { get; set; }
    public string MedicineName { get; set; } = "";
    public string BrandName { get; set; } = "";
    public decimal Quantity { get; set; }
    public decimal ReorderLevel { get; set; }
    public decimal Shortfall => Math.Max(0, ReorderLevel - Quantity);
}

public class ExpiryReportRow
{
    public long BatchId { get; set; }
    public string MedicineName { get; set; } = "";
    public string BatchNumber { get; set; } = "";
    public DateOnly ExpiryDate { get; set; }
    public int DaysRemaining { get; set; }
    public decimal Quantity { get; set; }
    public decimal ValueAtCost { get; set; }
    public string Status { get; set; } = "";
}

public class NotificationsViewModel
{
    public int UnreadCount { get; set; }
    public IReadOnlyList<Notification> Items { get; set; } = [];
}
