
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Domain;

namespace SmartParking.Web.Pages.Support;

public class ReviewsModel : AppPageModel
{
    private readonly IAppDbContext _db;

    public ReviewsModel(IAppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public int Rating { get; set; } = 5;

    [BindProperty]
    public string Comment { get; set; } = "";

    public List<Review> Items { get; private set; } = new();

    public double Average =>
        Items.Count == 0 ? 0 : Items.Average(r => r.Rating);

    public bool CanSubmitReview =>
        User.IsInRole("Customer");

    public async Task OnGetAsync()
    {
        // Customer, Staff và Admin đều được xem đánh giá
        Items = await _db.Reviews
            .Include(r => r.User)
            .Include(r => r.ParkingLot)
            .OrderByDescending(r => r.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Chỉ Customer mới được gửi đánh giá
        if (!User.IsInRole("Customer"))
        {
            return Forbid();
        }

        if (Rating < 1 || Rating > 5 ||
            string.IsNullOrWhiteSpace(Comment))
        {
            FlashError("Vui lòng chọn số sao (1-5) và nhập nhận xét.");
            return RedirectToPage();
        }

        var lot = await _db.ParkingLots
            .OrderBy(l => l.Id)
            .FirstOrDefaultAsync();

        if (lot == null)
        {
            FlashError("Chưa có bãi xe để đánh giá.");
            return RedirectToPage();
        }

        _db.Reviews.Add(new Review
        {
            UserId = CurrentUserId,
            ParkingLotId = lot.Id,
            Rating = Rating,
            Comment = Comment.Trim()
        });

        await _db.SaveChangesAsync();

        FlashOk("Cảm ơn bạn đã đánh giá!");

        return RedirectToPage();
    }
}
