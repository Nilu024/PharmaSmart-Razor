using Microsoft.EntityFrameworkCore;
using PharmaSmart.Core.Entities;
using PharmaSmart.Infrastructure;

namespace PharmaSmart.Web;

public static class DemoCatalogSeeder
{
    public static async Task SeedAsync(PharmaSmartDbContext db)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();

        var category = await db.Categories.FirstOrDefaultAsync(x => x.CategoryName == "Demo - Pain relief")
            ?? new Category { CategoryName = "Demo - Pain relief", Description = "Sample medicine category", Status = "Active" };
        var manufacturer = await db.Manufacturers.FirstOrDefaultAsync(x => x.ManufacturerName == "Demo - Health Labs")
            ?? new Manufacturer
            {
                ManufacturerName = "Demo - Health Labs",
                ContactNumber = "0000000000",
                Email = "demo@example.invalid",
                Address = "Demo data"
            };
        var paracetamol = await db.ActiveIngredients.FirstOrDefaultAsync(x => x.IngredientName == "Demo - Paracetamol")
            ?? new ActiveIngredient
            {
                IngredientName = "Demo - Paracetamol",
                StandardName = "Paracetamol",
                Description = "Sample active ingredient"
            };
        var amoxicillin = await db.ActiveIngredients.FirstOrDefaultAsync(x => x.IngredientName == "Demo - Amoxicillin")
            ?? new ActiveIngredient
            {
                IngredientName = "Demo - Amoxicillin",
                StandardName = "Amoxicillin",
                Description = "Sample active ingredient"
            };

        if (category.Id == 0) db.Categories.Add(category);
        if (manufacturer.Id == 0) db.Manufacturers.Add(manufacturer);
        if (paracetamol.Id == 0) db.ActiveIngredients.Add(paracetamol);
        if (amoxicillin.Id == 0) db.ActiveIngredients.Add(amoxicillin);
        await db.SaveChangesAsync();

        var painRelief = await FindOrAddMedicine(
            db, "Demo - Paracetamol 500 mg", "DemoCare", category, manufacturer, "Tablet", "500 mg", "OTC", "30049099");
        var antibiotic = await FindOrAddMedicine(
            db, "Demo - Amoxicillin 250 mg", "DemoMed", category, manufacturer, "Capsule", "250 mg", "Prescription", "30041090");

        await AddIngredientLink(db, painRelief, paracetamol, 500);
        await AddIngredientLink(db, antibiotic, amoxicillin, 250);
        await AddBaseUnit(db, painRelief, "Tablet");
        await AddBaseUnit(db, antibiotic, "Capsule");
        await AddBatch(db, painRelief, "DEMO-PARA-001", 5.00m, 4.00m, 2.50m, 100m, 360);
        await AddBatch(db, antibiotic, "DEMO-AMOX-001", 8.00m, 7.00m, 4.50m, 60m, 30);

        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private static async Task<Medicine> FindOrAddMedicine(
        PharmaSmartDbContext db,
        string name,
        string brand,
        Category category,
        Manufacturer manufacturer,
        string dosageForm,
        string strength,
        string prescriptionCategory,
        string hsnCode)
    {
        var medicine = await db.Medicines.FirstOrDefaultAsync(x => x.MedicineName == name && x.BrandName == brand);
        if (medicine is not null) return medicine;

        medicine = new Medicine
        {
            MedicineName = name,
            BrandName = brand,
            Category = category,
            Manufacturer = manufacturer,
            DosageForm = dosageForm,
            Strength = strength,
            PrescriptionCategory = prescriptionCategory,
            HsnCode = hsnCode,
            GstRate = 5,
            PackSize = 10,
            ReorderLevel = 10,
            Status = "Active"
        };
        db.Medicines.Add(medicine);
        await db.SaveChangesAsync();
        return medicine;
    }

    private static async Task AddIngredientLink(PharmaSmartDbContext db, Medicine medicine, ActiveIngredient ingredient, decimal strength)
    {
        if (db.MedicineIngredients.Local.Any(x => x.MedicineId == medicine.Id && x.IngredientId == ingredient.Id) ||
            await db.MedicineIngredients.AnyAsync(x => x.MedicineId == medicine.Id && x.IngredientId == ingredient.Id))
            return;

        db.MedicineIngredients.Add(new MedicineIngredient
        {
            MedicineId = medicine.Id,
            IngredientId = ingredient.Id,
            StrengthValue = strength,
            StrengthUnit = "mg"
        });
    }

    private static async Task AddBaseUnit(PharmaSmartDbContext db, Medicine medicine, string unitName)
    {
        if (db.MedicineUnits.Local.Any(x => x.MedicineId == medicine.Id && x.UnitName == unitName) ||
            await db.MedicineUnits.AnyAsync(x => x.MedicineId == medicine.Id && x.UnitName == unitName))
            return;

        db.MedicineUnits.Add(new MedicineUnit
        {
            MedicineId = medicine.Id,
            UnitName = unitName,
            UnitsPerBaseUnit = 1,
            IsBaseUnit = true
        });
    }

    private static async Task AddBatch(
        PharmaSmartDbContext db,
        Medicine medicine,
        string batchNumber,
        decimal mrp,
        decimal sellingPrice,
        decimal purchasePrice,
        decimal quantity,
        int expiryDays)
    {
        if (db.MedicineBatches.Local.Any(x => x.MedicineId == medicine.Id && x.BatchNumber == batchNumber) ||
            await db.MedicineBatches.AnyAsync(x => x.MedicineId == medicine.Id && x.BatchNumber == batchNumber))
            return;

        var today = DateOnly.FromDateTime(DateTime.Today);
        db.MedicineBatches.Add(new MedicineBatch
        {
            MedicineId = medicine.Id,
            BatchNumber = batchNumber,
            ManufacturingDate = today.AddDays(-90),
            ExpiryDate = today.AddDays(expiryDays),
            PurchasePrice = purchasePrice,
            Mrp = mrp,
            SellingPrice = sellingPrice,
            AvailableQuantity = quantity,
            ReservedQuantity = 0,
            Version = 1,
            Status = "Active"
        });
    }
}
