using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaSmart.Core.Entities;
using PharmaSmart.Infrastructure;
using PharmaSmart.Web.Models;

namespace PharmaSmart.Web.Controllers;

[Authorize]
public class NotificationsController(PharmaSmartDbContext db) : Controller
{
    private const int ExpiringWindowDays = 30;
    private const string ExpiredStockType = "ExpiredStock";
    private const string ExpiringBatchType = "ExpiringBatch";
    private const string LowStockType = "LowStock";

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (!TryGetUserId(out var userId)) return Forbid();

        await RefreshInventoryAlerts(userId);
        var items = await db.Notifications.AsNoTracking()
            .Where(x => x.RecipientId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .Take(100)
            .ToListAsync();
        var unreadCount = await db.Notifications.CountAsync(x => x.RecipientId == userId && !x.IsRead);

        return View(new NotificationsViewModel { Items = items, UnreadCount = unreadCount });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(long id)
    {
        if (!TryGetUserId(out var userId)) return Forbid();

        var notification = await db.Notifications
            .FirstOrDefaultAsync(x => x.Id == id && x.RecipientId == userId);
        if (notification is null) return NotFound();

        notification.IsRead = true;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllRead()
    {
        if (!TryGetUserId(out var userId)) return Forbid();

        var unread = await db.Notifications
            .Where(x => x.RecipientId == userId && !x.IsRead)
            .ToListAsync();
        foreach (var notification in unread)
            notification.IsRead = true;

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task RefreshInventoryAlerts(long recipientId)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var cutoff = today.AddDays(ExpiringWindowDays);
        var existing = await db.Notifications.AsNoTracking()
            .Where(x => x.RecipientId == recipientId &&
                        (x.NotificationType == ExpiredStockType ||
                         x.NotificationType == ExpiringBatchType ||
                         x.NotificationType == LowStockType))
            .Select(x => new { x.NotificationType, x.ReferenceType, x.ReferenceId })
            .ToListAsync();
        var known = existing
            .Where(x => x.ReferenceType is not null && x.ReferenceId.HasValue)
            .Select(x => (x.NotificationType, x.ReferenceType!, x.ReferenceId!.Value))
            .ToHashSet();
        var createdAt = DateTime.UtcNow;
        var additions = new List<Notification>();

        var batches = await db.MedicineBatches.AsNoTracking()
            .Include(x => x.Medicine)
            .Where(x => x.AvailableQuantity > 0 && x.ExpiryDate <= cutoff)
            .ToListAsync();

        foreach (var batch in batches)
        {
            var expired = batch.ExpiryDate <= today;
            var type = expired ? ExpiredStockType : ExpiringBatchType;
            var key = (type, "MedicineBatch", batch.Id);
            if (!known.Add(key)) continue;

            additions.Add(new Notification
            {
                RecipientId = recipientId,
                Title = expired ? $"Expired stock: {batch.Medicine.MedicineName}" : $"Batch expiring soon: {batch.Medicine.MedicineName}",
                Message = expired
                    ? $"Batch {batch.BatchNumber} expired on {batch.ExpiryDate:yyyy-MM-dd} and has {batch.AvailableQuantity:0.###} units remaining."
                    : $"Batch {batch.BatchNumber} expires on {batch.ExpiryDate:yyyy-MM-dd} and has {batch.AvailableQuantity:0.###} units remaining.",
                NotificationType = type,
                ReferenceType = "MedicineBatch",
                ReferenceId = batch.Id,
                CreatedAt = createdAt
            });
        }

        var medicines = await db.Medicines.AsNoTracking()
            .Where(x => x.Status == "Active")
            .Select(x => new { x.Id, x.MedicineName, x.ReorderLevel })
            .ToListAsync();
        var stockByMedicine = await db.MedicineBatches.AsNoTracking()
            .Where(x => x.Status == "Active" && x.ExpiryDate > today && x.AvailableQuantity > 0)
            .GroupBy(x => x.MedicineId)
            .Select(group => new { MedicineId = group.Key, Quantity = group.Sum(x => x.AvailableQuantity) })
            .ToDictionaryAsync(x => x.MedicineId, x => x.Quantity);

        foreach (var medicine in medicines)
        {
            stockByMedicine.TryGetValue(medicine.Id, out var quantity);
            if (quantity >= medicine.ReorderLevel) continue;

            var key = (LowStockType, "Medicine", medicine.Id);
            if (!known.Add(key)) continue;

            additions.Add(new Notification
            {
                RecipientId = recipientId,
                Title = $"Low stock: {medicine.MedicineName}",
                Message = $"Usable stock is {quantity:0.###}; reorder level is {medicine.ReorderLevel:0.###}.",
                NotificationType = LowStockType,
                ReferenceType = "Medicine",
                ReferenceId = medicine.Id,
                CreatedAt = createdAt
            });
        }

        if (additions.Count == 0) return;
        db.Notifications.AddRange(additions);
        await db.SaveChangesAsync();
    }

    private bool TryGetUserId(out long userId) =>
        long.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
}
