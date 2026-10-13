using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Services;
using SmartParking.Domain;

namespace SmartParking.Web.Pages.Support;

public class SupportTicketsModel : AppPageModel
{
    private readonly IAppDbContext _db;
    private readonly NotificationService _notifications;

    public SupportTicketsModel(IAppDbContext db, NotificationService notifications)
    {
        _db = db;
        _notifications = notifications;
    }

    [BindProperty]
    public string TicketSubject { get; set; } = "";

    [BindProperty]
    public string TicketMessage { get; set; } = "";

    [BindProperty]
    public string ReplyText { get; set; } = "";

    public List<SupportTicket> Items { get; private set; } = new();

    public async Task OnGetAsync()
    {
        var query = _db.SupportTickets.Include(t => t.User).AsQueryable();
        if (!IsStaff) query = query.Where(t => t.UserId == CurrentUserId);
        Items = await query.OrderBy(t => t.Status).ThenByDescending(t => t.CreatedAt).AsNoTracking().ToListAsync();
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        if (string.IsNullOrWhiteSpace(TicketSubject) || string.IsNullOrWhiteSpace(TicketMessage))
        {
            FlashError("Vui lòng nhập tiêu đề và nội dung.");
            return RedirectToPage();
        }

        _db.SupportTickets.Add(new SupportTicket { UserId = CurrentUserId, Subject = TicketSubject.Trim(), Message = TicketMessage.Trim() });
        await _db.SaveChangesAsync();
        FlashOk("Đã gửi yêu cầu hỗ trợ.");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostReplyAsync(int id)
    {
        if (!IsStaff) return Forbid();

        var ticket = await _db.SupportTickets.FirstOrDefaultAsync(t => t.Id == id);
        if (ticket == null || string.IsNullOrWhiteSpace(ReplyText))
        {
            FlashError("Không thể gửi phản hồi.");
            return RedirectToPage();
        }

        ticket.Reply = ReplyText.Trim();
        ticket.Status = SupportStatus.InProgress;
        await _db.SaveChangesAsync();
        await _notifications.PushAsync(ticket.UserId, "Phản hồi hỗ trợ", $"Yêu cầu \"{ticket.Subject}\" đã có phản hồi mới.");
        FlashOk("Đã gửi phản hồi.");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostCloseAsync(int id)
    {
        var ticket = await _db.SupportTickets.FirstOrDefaultAsync(t => t.Id == id);
        if (ticket == null || (!IsStaff && ticket.UserId != CurrentUserId))
        {
            FlashError("Không thể đóng yêu cầu này.");
            return RedirectToPage();
        }

        ticket.Status = SupportStatus.Closed;
        await _db.SaveChangesAsync();
        FlashOk("Đã đóng yêu cầu.");
        return RedirectToPage();
    }
}
