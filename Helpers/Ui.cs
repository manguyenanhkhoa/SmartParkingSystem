using System.Globalization;
using System.Net;
using Microsoft.AspNetCore.Html;
using SmartParking.Models;

namespace SmartParking.Helpers;

public static class Ui
{
    private static readonly CultureInfo Vn = new("vi-VN");

    public static string Money(decimal value) => value.ToString("N0", Vn) + "đ";

    public static string Million(decimal value) => (value / 1_000_000m).ToString("0.0", Vn) + " tr";

    public static string DateTimeText(DateTime value) => value.ToString("dd/MM · HH:mm", CultureInfo.InvariantCulture);

    public static string FullDateTime(DateTime value) => value.ToString("HH:mm · dd/MM/yyyy", CultureInfo.InvariantCulture);

    public static string Initial(string? name) => string.IsNullOrEmpty(name) ? "?" : name.Substring(0, 1).ToUpper();

    public static string ZoneName(string zone) => zone switch
    {
        "A" => "Cổng vào",
        "B" => "Khu giữa",
        _ => "Cổng ra"
    };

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

    public static IHtmlContent BookingBadge(BookingStatus status) => status switch
    {
        BookingStatus.Pending => Badge("Chờ xử lý", "amber"),
        BookingStatus.Confirmed => Badge("Đã xác nhận", "blue"),
        BookingStatus.Parked => Badge("Đang gửi", "green"),
        _ => Badge("Đã check-out", "gray")
    };

    public static IHtmlContent PaymentBadge(PaymentStatus status)
        => status == PaymentStatus.Done ? Badge("Hoàn tất", "green") : Badge("Chờ xử lý", "amber");

    public static IHtmlContent DeviceBadge(DeviceStatus status)
        => status == DeviceStatus.Online ? Badge("Online", "green") : Badge("Bảo trì", "amber");

    public static IHtmlContent UserBadge(bool active)
        => active ? Badge("Hoạt động", "green") : Badge("Chờ kích hoạt", "amber");
}
