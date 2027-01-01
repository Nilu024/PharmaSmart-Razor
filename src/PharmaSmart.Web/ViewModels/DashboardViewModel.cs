namespace PharmaSmart.Web.ViewModels;

public class DashboardViewModel
{
    public int MedicineCount { get; set; }
    public int BatchCount { get; set; }
    public int LowStockCount { get; set; }
    public int ExpiringSoonCount { get; set; }
    public int ExpiredBatchCount { get; set; }
    public decimal ValueAtRisk { get; set; }
}
