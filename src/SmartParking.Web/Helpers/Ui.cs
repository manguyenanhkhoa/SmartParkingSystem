using System.Globalization;
using System.Net;
using Microsoft.AspNetCore.Html;
using SmartParking.Domain;

namespace SmartParking.Web.Helpers;

public static class Ui
{
    private static readonly CultureInfo Vn = new("vi-VN");

    public static string Money(decimal value) => value.ToString("N0", Vn) + "đ";

    public static string Million(decimal value) => (value / 1_000_000m).ToString("0.0", Vn) + " tr";

    public static string DateTimeText(DateTime value) => value.ToString("dd/MM · HH:mm", CultureInfo.InvariantCulture);

    public static string FullDateTime(DateTime value) => value.ToString("HH:mm · dd/MM/yyyy", CultureInfo.InvariantCulture);

    public static string Initial(string? name) => string.IsNullOrEmpty(name) ? "?" : name.Substring(0, 1).ToUpper();

    public static string VehicleText(VehicleType type) => type == VehicleType.Motorbike ? "Xe máy" : "Ô tô";

    public static IHtmlContent Badge(string text, string tone)
        => new HtmlString($"<span class=\"badge {tone}\">{WebUtility.HtmlEncode(text)}</span>");

    public static string SlotClass(SlotStatus status) => status switch
    {
        SlotStatus.Free => "free",
        SlotStatus.Occupied => "occ",
        SlotStatus.Reserved => "res",
        _ => "mt"
    };

    public static string SlotText(SlotStatus status) => status switch
    {
        SlotStatus.Free => "Trống",
        SlotStatus.Occupied => "Đang sử dụng",
        SlotStatus.Reserved => "Đã đặt",
        _ => "Bảo trì"
    };

    public static IHtmlContent SlotBadge(SlotStatus status) => Badge(SlotText(status), status switch
    {
        SlotStatus.Free => "green",
        SlotStatus.Occupied => "blue",
        SlotStatus.Reserved => "amber",
        _ => "gray"
    });

    public static IHtmlContent ReservationBadge(ReservationStatus status) => status switch
    {
        ReservationStatus.Pending => Badge("Chờ xử lý", "amber"),
        ReservationStatus.Confirmed => Badge("Đã xác nhận", "blue"),
        ReservationStatus.CheckedIn => Badge("Đang gửi", "green"),
        ReservationStatus.Completed => Badge("Hoàn tất", "gray"),
        _ => Badge("Đã hủy", "red")
    };

    public static IHtmlContent SessionBadge(SessionStatus status)
        => status == SessionStatus.Active ? Badge("Đang gửi", "green") : Badge("Đã ra bãi", "gray");

    public static IHtmlContent TicketBadge(TicketStatus status) => status switch
    {
        TicketStatus.Active => Badge("Còn hiệu lực", "green"),
        TicketStatus.Used => Badge("Đã sử dụng", "gray"),
        _ => Badge("Báo mất", "red")
    };

    public static IHtmlContent InvoiceBadge(InvoiceStatus status)
        => status == InvoiceStatus.Paid ? Badge("Đã thanh toán", "green") : Badge("Chưa thanh toán", "amber");

    public static IHtmlContent DeviceBadge(DeviceStatus status) => status switch
    {
        DeviceStatus.Online => Badge("Online", "green"),
        DeviceStatus.Offline => Badge("Offline", "red"),
        _ => Badge("Bảo trì", "amber")
    };

    public static string DeviceTypeText(DeviceType type) => type switch
    {
        DeviceType.Sensor => "Cảm biến",
        DeviceType.Camera => "Camera",
        _ => "Cổng barrier"
    };

    public static IHtmlContent SupportBadge(SupportStatus status) => status switch
    {
        SupportStatus.Open => Badge("Mới", "amber"),
        SupportStatus.InProgress => Badge("Đang xử lý", "blue"),
        _ => Badge("Đã đóng", "gray")
    };

    public static string WalletTypeText(WalletTransactionType type) => type switch
    {
        WalletTransactionType.TopUp => "Nạp tiền",
        WalletTransactionType.Payment => "Thanh toán",
        _ => "Hoàn tiền"
    };
}
