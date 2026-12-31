using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace PharmaSmart.Web.Models;

public class CategoryViewModel
{
    public long Id { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Category name")]
    public string CategoryName { get; set; } = "";

    [StringLength(255)]
    public string? Description { get; set; }

    [Required, RegularExpression("^(Active|Inactive)$")]
    public string Status { get; set; } = "Active";
}

public class ManufacturerViewModel
{
    public long Id { get; set; }

    [Required, StringLength(150)]
    [Display(Name = "Manufacturer name")]
    public string ManufacturerName { get; set; } = "";

    [StringLength(20)]
    [Display(Name = "Contact number")]
    public string? ContactNumber { get; set; }

    [EmailAddress, StringLength(150)]
    public string? Email { get; set; }

    [StringLength(1000)]
    public string? Address { get; set; }
}

public class ActiveIngredientViewModel
{
    public long Id { get; set; }

    [Required, StringLength(150)]
    [Display(Name = "Ingredient name")]
    public string IngredientName { get; set; } = "";

    [Required, StringLength(150)]
    [Display(Name = "Standard name")]
    public string StandardName { get; set; } = "";

    [StringLength(1000)]
    public string? Description { get; set; }
}

public class MedicineBatchViewModel
{
    public long Id { get; set; }

    [Required]
    [Range(1, long.MaxValue)]
    [ModelBinder(BinderType = typeof(StrictNumericModelBinder))]
    [Display(Name = "Medicine")]
    public long MedicineId { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Batch number")]
    public string BatchNumber { get; set; } = "";

    [Display(Name = "Manufacturing date")]
    [DataType(DataType.Date)]
    public DateTime? ManufacturingDate { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Expiry date")]
    public DateTime ExpiryDate { get; set; } = DateTime.Today.AddYears(1);

    [Range(typeof(decimal), "0", "100000000")]
    [ModelBinder(BinderType = typeof(StrictNumericModelBinder))]
    [Display(Name = "Purchase price")]
    public decimal PurchasePrice { get; set; }

    [Range(typeof(decimal), "0", "100000000")]
    [ModelBinder(BinderType = typeof(StrictNumericModelBinder))]
    [Display(Name = "MRP")]
    public decimal Mrp { get; set; }

    [Range(typeof(decimal), "0", "100000000")]
    [ModelBinder(BinderType = typeof(StrictNumericModelBinder))]
    [Display(Name = "Selling price")]
    public decimal SellingPrice { get; set; }

    [Range(typeof(decimal), "0", "100000000")]
    [ModelBinder(BinderType = typeof(StrictNumericModelBinder))]
    [Display(Name = "Available quantity")]
    public decimal AvailableQuantity { get; set; }

    [Range(typeof(decimal), "0", "100000000")]
    [ModelBinder(BinderType = typeof(StrictNumericModelBinder))]
    [Display(Name = "Reserved quantity")]
    public decimal ReservedQuantity { get; set; }

    [Required, RegularExpression("^(Active|Inactive|Expired|Recalled)$")]
    public string Status { get; set; } = "Active";
}
