using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Services;
using SmartParking.Domain;

namespace SmartParking.Web.Pages.Payments;

public class WalletModel : AppPageModel
{
    private readonly IAppDbContext _db;
    private readonly PaymentService _payments;

    public WalletModel(IAppDbContext db, PaymentService payments)
    {
        _db = db;
        _payments = payments;
    }

    [BindProperty]
    public decimal Amount { get; set; } = 100000;

    public Wallet MyWallet { get; private set; } = null!;
    public List<WalletTransaction> Transactions { get; private set; } = new();

    public async Task OnGetAsync()
    {
        MyWallet = await _payments.GetOrCreateWalletAsync(CurrentUserId);
        Transactions = await _db.WalletTransactions
            .Where(t => t.WalletId == MyWallet.Id)
            .OrderByDescending(t => t.CreatedAt)
            .Take(30)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostTopUpAsync()
    {
        Flash(await _payments.TopUpAsync(CurrentUserId, Amount));
        return RedirectToPage();
    }
}
