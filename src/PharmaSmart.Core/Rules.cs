using PharmaSmart.Core.Entities;
namespace PharmaSmart.Core;

public static class Units
{
    // factor = base units in one of the unit (tablet 1, strip 10, box 100)
    public static decimal ToBase(decimal qty, decimal factor) =>
        qty > 0 && factor > 0 ? qty * factor : throw new ArgumentException("Quantity and factor must be positive.");
}

public static class Fefo
{
    public static List<(MedicineBatch Batch, decimal Qty)> Allocate(IEnumerable<MedicineBatch> batches, decimal need, DateOnly today)
    {
        if (need <= 0) throw new ArgumentException("Quantity must be positive.");
        var result = new List<(MedicineBatch, decimal)>();
        foreach (var b in batches.Where(b => b.Status == "Active" && b.ExpiryDate > today).OrderBy(b => b.ExpiryDate).ThenBy(b => b.Id))
        {
            var take = Math.Min(need, b.AvailableQuantity - b.ReservedQuantity);
            if (take <= 0) continue;
            result.Add((b, take));
            if ((need -= take) == 0) return result;
        }
        throw new InvalidOperationException("Insufficient eligible stock.");
    }
}

public static class Gst
{
    // For a tax-inclusive line amount
    public static (decimal Taxable, decimal Cgst, decimal Sgst, decimal Igst) Split(decimal gross, decimal rate, bool interState)
    {
        decimal R(decimal v) => Math.Round(v, 2, MidpointRounding.AwayFromZero);
        var taxable = R(gross * 100 / (100 + rate));
        var tax = gross - taxable;
        if (interState) return (taxable, 0, 0, tax);
        var half = R(tax / 2);
        return (taxable, half, tax - half, 0);
    }
}
