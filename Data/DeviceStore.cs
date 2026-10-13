using SmartParking.Models;

namespace SmartParking.Data;

public static class DeviceStore
{
    public static readonly List<Device> Devices = new()
    {
        new() { Code = "S3-01", Description = "Cảm biến chỗ đỗ",   Location = "Khu A",    Status = DeviceStatus.Online },
        new() { Code = "C1-02", Description = "Camera nhận diện",  Location = "Cổng vào", Status = DeviceStatus.Online },
        new() { Code = "S3-03", Description = "Cảm biến chỗ đỗ",   Location = "Khu C",    Status = DeviceStatus.Online },
        new() { Code = "G1-01", Description = "Cổng barrier",      Location = "Lối ra",   Status = DeviceStatus.Maintenance },
    };

    public static readonly List<Notification> Notifications = new()
    {
        new() { Title = "Cảm biến S3-01",       Detail = "Phát hiện chỗ trống mới tại khu A", Time = "10:24", Tone = "green" },
        new() { Title = "Thanh toán PAY086",    Detail = "Giao dịch đang chờ xử lý",          Time = "10:17", Tone = "amber" },
        new() { Title = "Yêu cầu hỗ trợ #ST014", Detail = "Khách cần hỗ trợ lấy vé",          Time = "09:56", Tone = "blue" },
        new() { Title = "Thiết bị G1-01",       Detail = "Cổng barrier cần kiểm tra",         Time = "09:40", Tone = "amber" },
    };
}
