using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Services;
using SmartParking.Domain;

namespace SmartParking.Web.Pages.Payments;

public class PaymentsIndexModel : AppPageModel
{
    private readonly IAppDbContext _db;
    private readonly PaymentService _payments;

    public PaymentsIndexModel(IAppDbContext db, PaymentService payments)
    {
        _db = db;
        _payments = payments;
    }

    [BindProperty]
    public int MethodId { get; set; }

    [BindProperty]
    public string? Promo { get; set; }

    public List<Invoice> Invoices { get; private set; } = new();
    public List<PaymentMethod> Methods { get; private set; } = new();
    public List<Promotion> Promotions { get; private set; } = new();

    public async Task OnGetAsync() => await LoadAsync();

    public async Task<IActionResult> OnPostPayAsync(int id)
    {
        Flash(await _payments.PayInvoiceAsync(id, MethodId, Promo, CurrentUserId, IsStaff));
        return RedirectToPage();
    }

    private async Task LoadAsync()
    {
        var query = _db.Invoices
            .Include(i => i.ParkingSession).ThenInclude(s => s.Vehicle)
            .Include(i => i.User)
            .AsQueryable();
        if (!IsStaff) query = query.Where(i => i.UserId == CurrentUserId);

        Invoices = await query.OrderBy(i => i.Status).ThenByDescending(i => i.CreatedAt).Take(40).AsNoTracking().ToListAsync();

        var methods = _db.PaymentMethods.Where(m => m.IsActive);
        if (!IsStaff) methods = methods.Where(m => m.Code != "CASH");
        Methods = await methods.OrderBy(m => m.Id).AsNoTracking().ToListAsync();

        var now = DateTime.Now;
        Promotions = await _db.Promotions
            .Where(p => p.IsActive && p.ValidFrom <= now && p.ValidTo >= now)
            .AsNoTracking()
            .ToListAsync();
    }
}
