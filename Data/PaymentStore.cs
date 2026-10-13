using SmartParking.Models;

namespace SmartParking.Data;

public static class PaymentStore
{
    public const decimal TodayRevenue = 18_600_000m;
    public const int TransactionCount = 342;
    public const int UnpaidCount = 12;
    public const int RefundCount = 2;

    public static readonly List<Payment> Recent = new()
    {
        new() { Id = "PAY087", BookingId = "BK1022", Method = "MoMo",     Time = new DateTime(2026, 10, 9, 10, 12, 0), Amount = 45000,  Status = PaymentStatus.Done },
        new() { Id = "PAY086", BookingId = "BK1021", Method = "VNPay",    Time = new DateTime(2026, 10, 9, 9, 34, 0),  Amount = 120000, Status = PaymentStatus.Pending },
        new() { Id = "PAY085", BookingId = "BK1020", Method = "Tiền mặt", Time = new DateTime(2026, 10, 9, 9, 12, 0),  Amount = 35000,  Status = PaymentStatus.Done },
        new() { Id = "PAY084", BookingId = "BK1019", Method = "MoMo",     Time = new DateTime(2026, 10, 9, 8, 55, 0),  Amount = 60000,  Status = PaymentStatus.Done },
    };

    public static readonly List<RevenuePoint> Revenue = new()
    {
        new() { Label = "03/10", Amount = 11_200_000 },
        new() { Label = "04/10", Amount = 13_800_000 },
        new() { Label = "05/10", Amount = 12_900_000 },
        new() { Label = "06/10", Amount = 15_600_000 },
        new() { Label = "07/10", Amount = 14_700_000 },
        new() { Label = "08/10", Amount = 17_300_000 },
        new() { Label = "09/10", Amount = 18_600_000 },
    };

    public static readonly List<PriceRule> Rules = new()
    {
        new() { Name = "Xe máy",              Detail = "5.000đ / giờ",       Tag = "Đang áp dụng", Tone = "green" },
        new() { Name = "Ô tô",                Detail = "25.000đ / giờ",      Tag = "Đang áp dụng", Tone = "green" },
        new() { Name = "Khuyến mãi giờ vàng", Detail = "Giảm 15%",           Tag = "08:00–10:00",  Tone = "amber" },
        new() { Name = "MoMo / VNPay",        Detail = "Thanh toán điện tử", Tag = "Đã kết nối",   Tone = "blue" },
    };
}
