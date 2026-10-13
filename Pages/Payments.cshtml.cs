using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartParking.Data;
using SmartParking.Models;

namespace SmartParking.Pages;

public class PaymentsModel : PageModel
{
    public decimal TodayRevenue => PaymentStore.TodayRevenue;
    public int TransactionCount => PaymentStore.TransactionCount;
    public int UnpaidCount => PaymentStore.UnpaidCount;
    public int RefundCount => PaymentStore.RefundCount;

    public List<RevenuePoint> Revenue => PaymentStore.Revenue;
    public List<PriceRule> Rules => PaymentStore.Rules;
    public List<Payment> Recent => PaymentStore.Recent;

    public int BarHeight(decimal amount)
    {
        var max = Revenue.Max(r => r.Amount);
        return max == 0 ? 0 : (int)(amount * 100 / max);
    }

    public void OnGet()
    {
    }
}
