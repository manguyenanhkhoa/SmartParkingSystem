using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Common;
using SmartParking.Domain;

namespace SmartParking.Application.Services;

public class PaymentService
{
    private readonly IAppDbContext _db;
    private readonly NotificationService _notifications;

    public PaymentService(IAppDbContext db, NotificationService notifications)
    {
        _db = db;
        _notifications = notifications;
    }

    public async Task<Promotion?> FindPromotionAsync(string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return null;
        var normalized = code.Trim().ToUpperInvariant();
        var now = DateTime.Now;
        return await _db.Promotions.FirstOrDefaultAsync(p => p.Code == normalized && p.IsActive && p.ValidFrom <= now && p.ValidTo >= now);
    }

    public async Task<Wallet> GetOrCreateWalletAsync(int userId)
    {
        var wallet = await _db.Wallets.FirstOrDefaultAsync(w => w.UserId == userId);
        if (wallet != null) return wallet;

        wallet = new Wallet { UserId = userId };
        _db.Wallets.Add(wallet);
        await _db.SaveChangesAsync();
        return wallet;
    }

    public async Task<Result> PayInvoiceAsync(int invoiceId, int methodId, string? promoCode, int actingUserId, bool isStaff)
    {
        var invoice = await _db.Invoices.FirstOrDefaultAsync(i => i.Id == invoiceId);
        if (invoice == null) return Result.Fail("Không tìm thấy hóa đơn.");
        if (invoice.Status == InvoiceStatus.Paid) return Result.Fail("Hóa đơn đã được thanh toán.");
        if (!isStaff && invoice.UserId != actingUserId) return Result.Fail("Bạn không có quyền thanh toán hóa đơn này.");

        var method = await _db.PaymentMethods.FirstOrDefaultAsync(m => m.Id == methodId && m.IsActive);
        if (method == null) return Result.Fail("Phương thức thanh toán không hợp lệ.");

        if (!string.IsNullOrWhiteSpace(promoCode))
        {
            var promo = await FindPromotionAsync(promoCode);
            if (promo == null) return Result.Fail("Mã khuyến mãi không hợp lệ hoặc đã hết hạn.");
            invoice.PromotionId = promo.Id;
            invoice.Discount = PricingCalculator.DiscountAmount(invoice.Subtotal, promo.DiscountPercent);
            invoice.Total = invoice.Subtotal - invoice.Discount;
        }

        if (method.Code == "WALLET")
        {
            if (invoice.UserId == null) return Result.Fail("Hóa đơn khách vãng lai không thể trả bằng ví.");
            var wallet = await GetOrCreateWalletAsync(invoice.UserId.Value);
            if (wallet.Balance < invoice.Total) return Result.Fail("Số dư ví không đủ.");

            wallet.Balance -= invoice.Total;
            _db.WalletTransactions.Add(new WalletTransaction
            {
                WalletId = wallet.Id,
                Type = WalletTransactionType.Payment,
                Amount = invoice.Total,
                Note = $"Thanh toán hóa đơn #{invoice.Id}",
                CreatedAt = DateTime.Now
            });
        }

        _db.Payments.Add(new Payment
        {
            InvoiceId = invoice.Id,
            PaymentMethodId = method.Id,
            Amount = invoice.Total,
            Status = PaymentStatus.Paid,
            Reference = "PAY" + DateTime.Now.ToString("yyMMddHHmmss"),
            PaidAt = DateTime.Now
        });
        invoice.Status = InvoiceStatus.Paid;
        await _db.SaveChangesAsync();

        if (invoice.UserId != null)
            await _notifications.PushAsync(invoice.UserId.Value, "Thanh toán thành công", $"Hóa đơn #{invoice.Id}: {invoice.Total:N0}đ qua {method.Name}.");

        return Result.Success($"Đã thanh toán {invoice.Total:N0}đ bằng {method.Name}.");
    }

    public async Task<Result> TopUpAsync(int userId, decimal amount)
    {
        if (amount < 10_000 || amount > 10_000_000) return Result.Fail("Số tiền nạp phải từ 10.000đ đến 10.000.000đ.");

        var wallet = await GetOrCreateWalletAsync(userId);
        wallet.Balance += amount;
        _db.WalletTransactions.Add(new WalletTransaction
        {
            WalletId = wallet.Id,
            Type = WalletTransactionType.TopUp,
            Amount = amount,
            Note = "Nạp tiền vào ví",
            CreatedAt = DateTime.Now
        });
        await _db.SaveChangesAsync();
        await _notifications.PushAsync(userId, "Nạp ví thành công", $"Đã nạp {amount:N0}đ vào ví.");
        return Result.Success($"Đã nạp {amount:N0}đ vào ví.");
    }
}
