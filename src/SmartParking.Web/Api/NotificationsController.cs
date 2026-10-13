using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Services;
using SmartParking.Web.Extensions;

namespace SmartParking.Web.Api;

[ApiController]
[Route("api/notifications")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class NotificationsController : ControllerBase
{
    private readonly IAppDbContext _db;
    private readonly NotificationService _notifications;

    public NotificationsController(IAppDbContext db, NotificationService notifications)
    {
        _db = db;
        _notifications = notifications;
    }

    [HttpGet]
    public async Task<IActionResult> Mine()
    {
        var userId = User.GetUserId()!.Value;
        var items = await _db.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(50)
            .Select(n => new { n.Id, n.Title, n.Message, n.IsRead, n.CreatedAt })
            .ToListAsync();
        return Ok(items);
    }

    [HttpPost("read-all")]
    public async Task<IActionResult> ReadAll()
    {
        await _notifications.MarkAllReadAsync(User.GetUserId()!.Value);
        return Ok(new { message = "Đã đánh dấu đã đọc." });
    }
}
