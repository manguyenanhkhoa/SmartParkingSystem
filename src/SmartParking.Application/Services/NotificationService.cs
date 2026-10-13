using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Domain;

namespace SmartParking.Application.Services;

public class NotificationService
{
    private readonly IAppDbContext _db;

    public NotificationService(IAppDbContext db)
    {
        _db = db;
    }

    public async Task PushAsync(int userId, string title, string message)
    {
        _db.Notifications.Add(new Notification { UserId = userId, Title = title, Message = message, CreatedAt = DateTime.Now });
        await _db.SaveChangesAsync();
    }

    public Task<int> UnreadCountAsync(int userId)
        => _db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);

    public async Task MarkAllReadAsync(int userId)
    {
        var items = await _db.Notifications.Where(n => n.UserId == userId && !n.IsRead).ToListAsync();
        foreach (var item in items) item.IsRead = true;
        await _db.SaveChangesAsync();
    }
}
