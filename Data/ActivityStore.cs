using SmartParking.Models;

namespace SmartParking.Data;

public static class ActivityStore
{
    public static readonly List<ActivityItem> Recent = new()
    {
        new() { Time = "10:24", Text = "51H-123.45 · check-in vào khu A",         Label = "Check-in", Tone = "green" },
        new() { Time = "10:17", Text = "Đặt chỗ #BK1024 · xe 30A-456.78",          Label = "Đặt chỗ",  Tone = "blue" },
        new() { Time = "10:12", Text = "Thanh toán #PAY087 · 45.000đ qua MoMo",    Label = "Hoàn tất", Tone = "green" },
        new() { Time = "09:58", Text = "59C-987.65 · check-out sau 2h 15p",        Label = "Check-out", Tone = "gray" },
    };
}
