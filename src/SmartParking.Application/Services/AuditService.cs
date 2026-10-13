using SmartParking.Application.Abstractions;
using SmartParking.Domain;

namespace SmartParking.Application.Services;

public class AuditService
{
    private readonly IAppDbContext _db;

    public AuditService(IAppDbContext db)
    {
        _db = db;
    }

    public async Task LogAsync(int? userId, string action, string detail = "")
    {
        _db.AuditLogs.Add(new AuditLog { UserId = userId, Action = action, Detail = detail, CreatedAt = DateTime.Now });
        await _db.SaveChangesAsync();
    }
}
