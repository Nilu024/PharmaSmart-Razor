using System.ComponentModel.DataAnnotations;

namespace PharmaSmart.Web.Models;

public class Medicine
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    [Display(Name = "Medicine code")]
    public string Code { get; set; } = "";

    [Required, StringLength(120)]
    [Display(Name = "Medicine name")]
    public string Name { get; set; } = "";

    [StringLength(80)]
    public string? Category { get; set; }

    [StringLength(80)]
    public string? Manufacturer { get; set; }

    [Range(0, 1000000)]
    [DataType(DataType.Currency)]
    [Display(Name = "Unit cost (₹)")]
    public decimal UnitCost { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<MedicineBatch> Batches { get; set; } = new List<MedicineBatch>();
}
