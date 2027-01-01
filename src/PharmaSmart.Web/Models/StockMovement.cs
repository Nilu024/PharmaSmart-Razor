using System.ComponentModel.DataAnnotations;

namespace PharmaSmart.Web.Models;

public class StockMovement
{
    public int Id { get; set; }
    public int MedicineBatchId { get; set; }
    public MedicineBatch? MedicineBatch { get; set; }

    [Required, StringLength(10)]
    public string MovementType { get; set; } = "IN";

    [Range(1, 1000000)]
    public int Quantity { get; set; }

    [StringLength(250)]
    public string? Remarks { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
