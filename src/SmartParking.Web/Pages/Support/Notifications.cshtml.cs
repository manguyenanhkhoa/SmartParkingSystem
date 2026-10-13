using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Services;
using SmartParking.Domain;

namespace SmartParking.Web.Pages.Support;

public class NotificationsModel : AppPageModel
{
    private readonly IAppDbContext _db;
    private readonly NotificationService _notifications;

    public NotificationsModel(IAppDbContext db, NotificationService notifications)
    {
        _db = db;
        _notifications = notifications;
    }

    [BindProperty]
    public int SendUserId { get; set; }

    [BindProperty]
    public string SendTitle { get; set; } = "";

    [BindProperty]
    public string SendMessage { get; set; } = "";

    public List<Notification> Items { get; private set; } = new();
    public List<AppUser> Users { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Items = await _db.Notifications
            .Where(n => n.UserId == CurrentUserId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(50)
            .AsNoTracking()
            .ToListAsync();

        if (IsStaff) Users = await _db.Users.OrderBy(u => u.FullName).AsNoTracking().ToListAsync();
    }

    public async Task<IActionResult> OnPostReadAllAsync()
    {
        await _notifications.MarkAllReadAsync(CurrentUserId);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostSendAsync()
    {
        if (!IsStaff) return Forbid();
        if (string.IsNullOrWhiteSpace(SendTitle) || string.IsNullOrWhiteSpace(SendMessage))
        {
            FlashError("Vui lòng nhập tiêu đề và nội dung.");
            return RedirectToPage();
        }

        await _notifications.PushAsync(SendUserId, SendTitle.Trim(), SendMessage.Trim());
        FlashOk("Đã gửi thông báo.");
        return RedirectToPage();
    }
}
