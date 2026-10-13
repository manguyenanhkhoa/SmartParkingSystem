using SmartParking.Models;

namespace SmartParking.Data;

public static class UserStore
{
    public static readonly List<AppUser> All = new()
    {
        new() { Name = "Nguyễn Minh Anh", Email = "minhanh@example.com",  Password = "123456", Role = "Quản trị viên", Modules = "Auth · Permission",     Active = true },
        new() { Name = "Trần Quang Huy",  Email = "quanghuy@example.com", Password = "123456", Role = "Nhân viên",     Modules = "Parking · Sensor",       Active = true },
        new() { Name = "Lê Thu Hà",       Email = "thuha@example.com",    Password = "123456", Role = "Nhân viên",     Modules = "Booking · Ticket",       Active = true },
        new() { Name = "Phạm Gia Bảo",    Email = "giabao@example.com",   Password = "123456", Role = "Nhân viên",     Modules = "Payment · Pricing",      Active = false },
        new() { Name = "Vũ Ngọc Linh",    Email = "ngoclinh@example.com", Password = "123456", Role = "Hỗ trợ",        Modules = "Notification · Support", Active = true },
    };
}
