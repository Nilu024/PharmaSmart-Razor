using System.ComponentModel.DataAnnotations;

namespace PharmaSmart.Web.Models;

public class MedicineBatch
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Medicine")]
    public int MedicineId { get; set; }
    public Medicine? Medicine { get; set; }

    [Required, StringLength(40)]
    [Display(Name = "Batch number")]
    public string BatchNumber { get; set; } = "";

    [DataType(DataType.Date)]
    [Display(Name = "Manufacturing date")]
    public DateTime? ManufacturingDate { get; set; }

    [Required, DataType(DataType.Date)]
    [Display(Name = "Expiry date")]
    public DateTime ExpiryDate { get; set; }

    [Range(0, 1000000)]
    [Display(Name = "Available quantity")]
    public int AvailableQuantity { get; set; }

    [Range(0, 1000000)]
    [Display(Name = "Unit cost (₹)")]
    public decimal UnitCost { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = "ACTIVE";

    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
    public ICollection<ExpiryAction> ExpiryActions { get; set; } = new List<ExpiryAction>();
}
