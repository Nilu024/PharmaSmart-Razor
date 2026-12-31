using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace PharmaSmart.Web.Models;

public class MedicineFormViewModel
{
    public long Id { get; set; }

    [Required]
    [StringLength(150)]
    [Display(Name = "Medicine name")]
    public string MedicineName { get; set; } = "";

    [Required]
    [StringLength(150)]
    [Display(Name = "Brand name")]
    public string BrandName { get; set; } = "";

    [Required]
    [Range(1, long.MaxValue, ErrorMessage = "Select a category.")]
    [ModelBinder(BinderType = typeof(StrictNumericModelBinder))]
    [Display(Name = "Category")]
    public long CategoryId { get; set; }

    [Required]
    [Range(1, long.MaxValue, ErrorMessage = "Select a manufacturer.")]
    [ModelBinder(BinderType = typeof(StrictNumericModelBinder))]
    [Display(Name = "Manufacturer")]
    public long ManufacturerId { get; set; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Dosage form")]
    public string DosageForm { get; set; } = "";

    [Required]
    [StringLength(50)]
    public string Strength { get; set; } = "";

    [Required]
    [Display(Name = "Prescription category")]
    public string PrescriptionCategory { get; set; } = "OTC";

    [Required]
    [StringLength(20)]
    [RegularExpression(@"^[0-9]+$", ErrorMessage = "HSN code must contain digits only.")]
    [Display(Name = "HSN code")]
    public string HsnCode { get; set; } = "";

    [Required]
    [Range(typeof(decimal), "0", "28", ErrorMessage = "GST rate must be between 0 and 28 percent.")]
    [Display(Name = "GST rate (%)")]
    [DisplayFormat(DataFormatString = "{0:0.##}")]
    [ModelBinder(BinderType = typeof(StrictNumericModelBinder))]
    public decimal GstRate { get; set; }

    [Required]
    [Range(1, 100000)]
    [ModelBinder(BinderType = typeof(StrictNumericModelBinder))]
    [Display(Name = "Pack size")]
    public int PackSize { get; set; } = 1;

    [Required]
    [Range(typeof(decimal), "0", "100000000", ErrorMessage = "Reorder level cannot be negative.")]
    [ModelBinder(BinderType = typeof(StrictNumericModelBinder))]
    [Display(Name = "Reorder level")]
    public decimal ReorderLevel { get; set; }

    [Required]
    [RegularExpression("^(Active|Inactive)$")]
    public string Status { get; set; } = "Active";
}

public class MedicineListViewModel
{
    public IReadOnlyList<MedicineListItem> Items { get; set; } = [];
    public string Search { get; set; } = "";
    public string Status { get; set; } = "";
    public int Page { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalCount { get; set; }
}

public class MedicineListItem
{
    public long Id { get; set; }
    public string MedicineName { get; set; } = "";
    public string BrandName { get; set; } = "";
    public string CategoryName { get; set; } = "";
    public string ManufacturerName { get; set; } = "";
    public string Strength { get; set; } = "";
    public string DosageForm { get; set; } = "";
    public string HsnCode { get; set; } = "";
    public decimal GstRate { get; set; }
    public string Status { get; set; } = "";
}
