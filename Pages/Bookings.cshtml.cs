using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartParking.Data;
using SmartParking.Models;

namespace SmartParking.Pages;

public class BookingsModel : PageModel
{
    public static readonly (string Key, string Text, BookingStatus? Status)[] Tabs =
    {
        ("", "Tất cả", null),
        ("pending", "Chờ xử lý", BookingStatus.Pending),
        ("confirmed", "Đã xác nhận", BookingStatus.Confirmed),
        ("parked", "Đang gửi", BookingStatus.Parked),
        ("done", "Đã check-out", BookingStatus.CheckedOut)
    };

    [BindProperty(SupportsGet = true)]
    public string? Tab { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Q { get; set; }

    public List<Booking> Items { get; private set; } = new();

    public int Total => BookingStore.All.Count;

    public int CountOf(BookingStatus status) => BookingStore.All.Count(b => b.Status == status);

    public void OnGet()
    {
        var status = Tabs.FirstOrDefault(t => t.Key == (Tab ?? "")).Status;

        IEnumerable<Booking> query = BookingStore.All;

        if (status != null)
        {
            query = query.Where(b => b.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(Q))
        {
            query = query.Where(b =>
                b.Id.Contains(Q, StringComparison.OrdinalIgnoreCase) ||
                b.Plate.Contains(Q, StringComparison.OrdinalIgnoreCase) ||
                b.Customer.Contains(Q, StringComparison.OrdinalIgnoreCase));
        }

        Items = query.OrderByDescending(b => b.Id).ToList();
    }

    public IActionResult OnPostConfirm(string id, string? tab, string? q)
    {
        var booking = BookingStore.All.FirstOrDefault(b => b.Id == id);
        if (booking != null && booking.Status == BookingStatus.Pending)
        {
            booking.Status = BookingStatus.Confirmed;
        }
        return RedirectToPage(new { tab, q });
    }
}
