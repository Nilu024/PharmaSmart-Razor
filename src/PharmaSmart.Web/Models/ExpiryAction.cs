using System.ComponentModel.DataAnnotations;

namespace PharmaSmart.Web.Models;

public class ExpiryAction
{
    public int Id { get; set; }
    public int MedicineBatchId { get; set; }
    public MedicineBatch? MedicineBatch { get; set; }

    [Required, StringLength(20)]
    [Display(Name = "Action")]
    public string ActionType { get; set; } = "QUARANTINE";

    [Range(0, 100000000)]
    [Display(Name = "Value at risk (₹)")]
    public decimal ValueAtRisk { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = "PENDING";

    [StringLength(250)]
    public string? Remarks { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
