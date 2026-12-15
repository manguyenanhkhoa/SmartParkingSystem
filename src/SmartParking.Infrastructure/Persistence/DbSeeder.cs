using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SmartParking.Application.Common;
using SmartParking.Domain;

namespace SmartParking.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        //for (var attempt = 1; ; attempt++)
        //{
        //    try
        //    {
        //        if (db.Database.GetMigrations().Any()) await db.Database.MigrateAsync();
        //        else await db.Database.EnsureCreatedAsync();
        //        break;
        //    }
        //    catch when (attempt < 10)
        //    {
        //        await Task.Delay(TimeSpan.FromSeconds(3));
        //    }
        //}

        // PostgreSQL: tạo database schema từ AppDbContext
        for (var attempt = 1; ; attempt++) {
            try {
                await db.Database.EnsureCreatedAsync();
                break;
            }
            catch when (attempt < 10) {
                await Task.Delay(TimeSpan.FromSeconds(3));
            }
        }


        if (await db.Roles.AnyAsync()) return;
        await SeedAsync(db);
    }

    private static async Task SeedAsync(AppDbContext db)
    {
        var adminRole = new Role { Name = RoleNames.Admin, Description = "Quản trị hệ thống" };
        var staffRole = new Role { Name = RoleNames.Staff, Description = "Nhân viên vận hành bãi xe" };
        var customerRole = new Role { Name = RoleNames.Customer, Description = "Khách hàng" };
        db.Roles.AddRange(adminRole, staffRole, customerRole);

        AppUser MakeUser(string name, string email, string password, Role role, decimal balance, string phone)
        {
            var user = new AppUser
            {
                FullName = name,
                Email = email,
                PasswordHash = Passwords.Hash(password),
                Phone = phone,
                Wallet = new Wallet { Balance = balance }
            };
            user.UserRoles.Add(new UserRole { Role = role });
            db.Users.Add(user);
            return user;
        }

        var admin = MakeUser("Nguyễn Minh Anh", "admin@smartparking.vn", "Admin@123", adminRole, 0, "0901000001");
        var staff = MakeUser("Trần Quang Huy", "staff@smartparking.vn", "Staff@123", staffRole, 0, "0901000002");
        var customer = MakeUser("Lê Thu Hà", "customer@smartparking.vn", "Customer@123", customerRole, 200_000, "0901000003");
        var customer2 = MakeUser("Vũ Ngọc Linh", "linh@smartparking.vn", "Customer@123", customerRole, 0, "0901000004");

        db.SystemSettings.AddRange(
            new SystemSetting { Key = "Sensor.Simulator", Value = "on", Description = "Bật/tắt cảm biến giả lập (on hoặc off)" },
            new SystemSetting { Key = "Sensor.IntervalSeconds", Value = "12", Description = "Chu kỳ giả lập cảm biến (giây, tối thiểu 3)" },
            new SystemSetting { Key = "Reservation.MaxHours", Value = "12", Description = "Số giờ tối đa cho mỗi lần đặt chỗ" },
            new SystemSetting { Key = "Support.Email", Value = "support@smartparking.vn", Description = "Email hỗ trợ khách hàng" });

        var lot = new ParkingLot { Name = "Bãi xe trung tâm", Address = "12 Nguyễn Huệ, Quận 1, TP.HCM" };
        ParkingZone MakeZone(string letter, string description, VehicleType type, params int[] maintenance)
        {
            var zone = new ParkingZone { ParkingLot = lot, Name = "Khu " + letter, Description = description };
            for (var i = 1; i <= 10; i++)
            {
                zone.Slots.Add(new ParkingSlot
                {
                    Code = $"{letter}{i:00}",
                    Type = type,
                    Status = maintenance.Contains(i) ? SlotStatus.Maintenance : SlotStatus.Free
                });
            }
            lot.Zones.Add(zone);
            return zone;
        }
        var zoneA = MakeZone("A", "Khu xe máy", VehicleType.Motorbike, 10);
        var zoneB = MakeZone("B", "Khu ô tô tầng 1", VehicleType.Car);
        var zoneC = MakeZone("C", "Khu ô tô tầng 2", VehicleType.Car, 5);
        db.ParkingLots.Add(lot);

        db.Devices.AddRange(
            new Device { ParkingZone = zoneA, Code = "S3-01", Name = "Cảm biến khu A", Type = DeviceType.Sensor, LastSeenAt = DateTime.Now },
            new Device { ParkingZone = zoneB, Code = "S3-02", Name = "Cảm biến khu B", Type = DeviceType.Sensor, LastSeenAt = DateTime.Now },
            new Device { ParkingZone = zoneC, Code = "S3-03", Name = "Cảm biến khu C", Type = DeviceType.Sensor, LastSeenAt = DateTime.Now },
            new Device { Code = "C1-02", Name = "Camera nhận diện cổng vào", Type = DeviceType.Camera, LastSeenAt = DateTime.Now },
            new Device { Code = "G1-01", Name = "Cổng barrier lối ra", Type = DeviceType.Barrier, Status = DeviceStatus.Maintenance });

        db.PricingRules.AddRange(
            new PricingRule { VehicleType = VehicleType.Motorbike, PricePerHour = 5_000, MaxPerDay = 30_000 },
            new PricingRule { VehicleType = VehicleType.Car, PricePerHour = 25_000, MaxPerDay = 150_000 });

        db.Promotions.AddRange(
            new Promotion { Code = "WELCOME10", Description = "Giảm 10% cho mọi hóa đơn", DiscountPercent = 10, ValidFrom = DateTime.Today.AddDays(-30), ValidTo = DateTime.Today.AddYears(1) },
            new Promotion { Code = "GOLDEN15", Description = "Giảm 15% giờ vàng", DiscountPercent = 15, ValidFrom = DateTime.Today.AddDays(-30), ValidTo = DateTime.Today.AddMonths(6) });

        var cash = new PaymentMethod { Code = "CASH", Name = "Tiền mặt" };
        var wallet = new PaymentMethod { Code = "WALLET", Name = "Ví SmartParking" };
        var momo = new PaymentMethod { Code = "MOMO", Name = "MoMo" };
        var vnpay = new PaymentMethod { Code = "VNPAY", Name = "VNPay" };
        db.PaymentMethods.AddRange(cash, wallet, momo, vnpay);

        var car = new Vehicle { User = customer, Plate = "51H-123.45", Type = VehicleType.Car };
        var bike = new Vehicle { User = customer, Plate = "59X1-678.90", Type = VehicleType.Motorbike };
        var car2 = new Vehicle { User = customer2, Plate = "30A-456.78", Type = VehicleType.Car };
        db.Vehicles.AddRange(car, bike, car2);

        for (var day = 6; day >= 0; day--)
        {
            var hours = 2 + day % 4;
            var checkIn = DateTime.Today.AddDays(-day).AddHours(8 + day % 3);
            var checkOut = checkIn.AddHours(hours);
            var fee = hours * 25_000m;

            var session = new ParkingSession
            {
                Vehicle = car,
                ParkingSlot = zoneB.Slots[day],
                CheckInTime = checkIn,
                CheckOutTime = checkOut,
                Status = SessionStatus.Completed,
                Fee = fee
            };
            session.Tickets.Add(new Ticket { Code = "TK-DEMO" + (day + 1).ToString("00"), Status = TicketStatus.Used, IssuedAt = checkIn });

            var invoice = new Invoice
            {
                ParkingSession = session,
                User = customer,
                Subtotal = fee,
                Total = fee,
                Status = InvoiceStatus.Paid,
                CreatedAt = checkOut
            };
            invoice.Payments.Add(new Payment
            {
                PaymentMethod = day % 2 == 0 ? momo : cash,
                Amount = fee,
                Status = PaymentStatus.Paid,
                Reference = "PAYDEMO" + (day + 1).ToString("00"),
                PaidAt = checkOut
            });
            db.ParkingSessions.Add(session);
            db.Invoices.Add(invoice);
        }

        db.Notifications.AddRange(
            new Notification { User = customer, Title = "Chào mừng", Message = "Chào mừng bạn đến với SmartParking. Hãy thêm xe và đặt chỗ đầu tiên nhé!" },
            new Notification { User = customer, Title = "Khuyến mãi", Message = "Nhập mã WELCOME10 để giảm 10% khi thanh toán." },
            new Notification { User = staff, Title = "Ca làm hôm nay", Message = "Bạn có ca sáng tại Bãi xe trung tâm." });

        db.Reviews.AddRange(
            new Review { User = customer, ParkingLot = lot, Rating = 5, Comment = "Bãi sạch sẽ, đặt chỗ nhanh, thanh toán tiện." },
            new Review { User = customer2, ParkingLot = lot, Rating = 4, Comment = "Sơ đồ chỗ đỗ dễ nhìn, cập nhật realtime rất ổn." });

        db.SupportTickets.Add(new SupportTicket
        {
            User = customer,
            Subject = "Quên vé gửi xe",
            Message = "Mình làm mất vé khi lấy xe, cần hỗ trợ xác minh biển số.",
            Status = SupportStatus.Open
        });

        var emp1 = new Employee { User = staff, FullName = "Trần Quang Huy", Position = "Quản lý ca", Phone = "0901000002" };
        var emp2 = new Employee { FullName = "Phạm Gia Bảo", Position = "Bảo vệ cổng vào", Phone = "0901000005" };
        var emp3 = new Employee { FullName = "Hoàng Yến Nhi", Position = "Thu ngân", Phone = "0901000006" };
        db.Employees.AddRange(emp1, emp2, emp3);

        db.Shifts.AddRange(
            new Shift { Employee = emp1, ParkingLot = lot, StartTime = DateTime.Today.AddHours(6), EndTime = DateTime.Today.AddHours(14), Note = "Ca sáng" },
            new Shift { Employee = emp2, ParkingLot = lot, StartTime = DateTime.Today.AddHours(6), EndTime = DateTime.Today.AddHours(14), Note = "Ca sáng" },
            new Shift { Employee = emp3, ParkingLot = lot, StartTime = DateTime.Today.AddHours(14), EndTime = DateTime.Today.AddHours(22), Note = "Ca chiều" });

        db.AuditLogs.Add(new AuditLog { User = admin, Action = "SeedData", Detail = "Khởi tạo dữ liệu mẫu" });

        await db.SaveChangesAsync();
    }
}
