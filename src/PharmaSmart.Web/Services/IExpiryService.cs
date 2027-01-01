using PharmaSmart.Web.Models;

namespace PharmaSmart.Web.Services;

public interface IExpiryService
{
    Task<List<MedicineBatch>> GetExpiringSoonAsync();
    Task<List<MedicineBatch>> GetExpiredAsync();
    Task<List<ExpiryAction>> GetActionsAsync();
    Task RecordActionAsync(int batchId, string actionType, string? remarks);
}
