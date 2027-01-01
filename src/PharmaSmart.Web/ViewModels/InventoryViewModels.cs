using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PharmaSmart.Web.ViewModels;

public class AddBatchViewModel
{
    [Required]
    [Display(Name = "Medicine")]
    public int MedicineId { get; set; }

    [Required, StringLength(40)]
    [Display(Name = "Batch number")]
    public string BatchNumber { get; set; } = "";

    [DataType(DataType.Date)]
    public DateTime? ManufacturingDate { get; set; }

    [Required, DataType(DataType.Date)]
    public DateTime ExpiryDate { get; set; } = DateTime.Today.AddMonths(12);

    [Range(0, 1000000)]
    public int AvailableQuantity { get; set; }

    [Range(0, 1000000)]
    [Display(Name = "Unit cost (₹)")]
    public decimal UnitCost { get; set; }

    public IEnumerable<SelectListItem> Medicines { get; set; } = [];
}

public class StockUpdateViewModel
{
    public int BatchId { get; set; }
    public string BatchNumber { get; set; } = "";
    public string MedicineName { get; set; } = "";
    public int CurrentQuantity { get; set; }

    [Required]
    [Display(Name = "Movement")]
    public string MovementType { get; set; } = "IN";

    [Range(1, 1000000)]
    public int Quantity { get; set; }

    [StringLength(250)]
    public string? Remarks { get; set; }
}
