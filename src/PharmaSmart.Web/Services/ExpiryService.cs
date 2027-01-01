using Microsoft.EntityFrameworkCore;
using PharmaSmart.Web.Data;
using PharmaSmart.Web.Models;

namespace PharmaSmart.Web.Services;

public class ExpiryService(PharmaSmartDbContext db) : IExpiryService
{
    private const int AlertWindowDays = 30;

    public Task<List<MedicineBatch>> GetExpiringSoonAsync()
    {
        var today = DateTime.Today;
        var alertDate = today.AddDays(AlertWindowDays);
        return db.MedicineBatches.Include(b => b.Medicine)
            .Where(b => b.ExpiryDate >= today && b.ExpiryDate <= alertDate
                && b.AvailableQuantity > 0 && b.Status == "ACTIVE")
            .OrderBy(b => b.ExpiryDate).ToListAsync();
    }

    public Task<List<MedicineBatch>> GetExpiredAsync() =>
        db.MedicineBatches.Include(b => b.Medicine)
            .Where(b => b.ExpiryDate < DateTime.Today && b.AvailableQuantity > 0)
            .OrderBy(b => b.ExpiryDate).ToListAsync();

    public Task<List<ExpiryAction>> GetActionsAsync() =>
        db.ExpiryActions.Include(a => a.MedicineBatch)
            .ThenInclude(b => b!.Medicine)
            .OrderByDescending(a => a.CreatedAt).ToListAsync();

    public async Task RecordActionAsync(int batchId, string actionType, string? remarks)
    {
        if (actionType is not ("QUARANTINE" or "DISPOSAL"))
            throw new InvalidOperationException("Choose QUARANTINE or DISPOSAL.");

        var batch = await db.MedicineBatches.Include(b => b.Medicine)
            .FirstOrDefaultAsync(b => b.Id == batchId);

        if (batch is null) throw new InvalidOperationException("Batch not found.");

        decimal valueAtRisk = batch.AvailableQuantity * batch.UnitCost;
        db.ExpiryActions.Add(new ExpiryAction
        {
            MedicineBatchId = batch.Id,
            ActionType = actionType,
            ValueAtRisk = valueAtRisk,
            Status = "PENDING",
            Remarks = remarks
        });

        if (actionType == "QUARANTINE")
            batch.Status = "QUARANTINED";
        else
        {
            batch.Status = "DISPOSED";
            batch.AvailableQuantity = 0;
        }

        await db.SaveChangesAsync();
    }
}
