# Phiếu tự chọn module

Nhóm tối đa 5 người, mỗi người chọn 1 module, làm trọn chiều dọc: Database, API/Backend, Frontend, Test, Tích hợp.
Điền tên vào bảng rồi cả nhóm chốt.

| Module | Người chọn | Đã chốt |
|---|---|---|
| 1. Auth · User · Permission | ____________________ | [ ] |
| 2. Parking Lot · Zone · Slot · Sensor | ____________________ | [ ] |
| 3. Booking · Vehicle · Check-in/out · Ticket | ____________________ | [ ] |
| 4. Payment · Pricing · Promotion · Wallet | ____________________ | [ ] |
| 5. Notification · Dashboard · Support | ____________________ | [ ] |

Nhóm chốt công nghệ giao diện: **Razor Pages** (đã có sẵn trong code này).

## Mỗi module nằm ở những file nào

### Module 1 – Auth · User · Permission
- Bảng (6): Users, Roles, UserRoles, RefreshTokens, AuditLogs, SystemSettings
- Domain: `Domain/UserEntities.cs`
- Nghiệp vụ: `Application/Services/AuthService.cs`, `AuditService.cs`, `Application/Common/Passwords.cs`, `Application/Abstractions/ITokenService.cs`
- Hạ tầng: `Infrastructure/Security/JwtTokenService.cs`
- API: `Web/Api/AuthController.cs` (register, login, refresh, me)
- Giao diện: `Web/Pages/Account/*` (đăng nhập, đăng ký, hồ sơ), `Web/Pages/Admin/Users`, `Web/Pages/Admin/System`
- Khác: `Web/Extensions/SignInHelper.cs`, `ClaimsExtensions.cs`, phần cấu hình đăng nhập và phân quyền trong `Web/Program.cs`
- Test: `Tests/AuthServiceTests.cs`, `PasswordsTests.cs`
- Việc nên làm thêm: quên mật khẩu, khóa tài khoản sau nhiều lần đăng nhập sai, phân quyền chi tiết theo chức năng

### Module 2 – Parking Lot · Zone · Slot · Sensor
- Bảng (5): ParkingLots, ParkingZones, ParkingSlots, Devices, SensorLogs
- Domain: `Domain/ParkingEntities.cs`
- Nghiệp vụ: `Application/Services/ParkingService.cs`, `Application/Abstractions/IRealtimeNotifier.cs`
- Realtime: `Web/Hubs/ParkingHub.cs`, `Web/Services/SignalRNotifier.cs`, `Web/Services/SensorSimulator.cs`
- API: `Web/Api/SlotsController.cs`
- Giao diện: `Web/Pages/Parking/Map`, `Web/Pages/Staff/ManageParking`, `Web/Pages/Staff/Devices`
- Việc nên làm thêm: sửa/xóa bãi-khu-chỗ, nhiều tầng, thống kê tỉ lệ lấp đầy theo giờ

### Module 3 – Booking · Vehicle · Check-in/out · Ticket
- Bảng (4): Vehicles, Reservations, ParkingSessions, Tickets
- Domain: `Domain/BookingEntities.cs`
- Nghiệp vụ: `Application/Services/BookingService.cs`
- API: `Web/Api/ReservationsController.cs`, `SessionsController.cs`
- Giao diện: `Web/Pages/Bookings/*`, `Web/Pages/Staff/Sessions`
- Test: `Tests/BookingFlowTests.cs`
- Việc nên làm thêm: tự hủy đặt chỗ quá giờ, phạt mất vé, in vé QR

### Module 4 – Payment · Pricing · Promotion · Wallet
- Bảng (7): PricingRules, Promotions, Payments, PaymentMethods, Invoices, Wallets, WalletTransactions
- Domain: `Domain/PaymentEntities.cs`
- Nghiệp vụ: `Application/Services/PaymentService.cs`, `Application/Common/PricingCalculator.cs`
- API: `Web/Api/PaymentsController.cs`
- Giao diện: `Web/Pages/Payments/*`, `Web/Pages/Admin/Pricing`
- Test: `Tests/PricingCalculatorTests.cs`, phần thanh toán trong `BookingFlowTests.cs`
- Việc nên làm thêm: hoàn tiền, giá theo khung giờ, kết nối cổng thanh toán sandbox (VNPay, MoMo)

### Module 5 – Notification · Dashboard · Support
- Bảng (5): Notifications, Reviews, SupportTickets, Employees, Shifts
- Domain: `Domain/OperationEntities.cs`
- Nghiệp vụ: `Application/Services/NotificationService.cs`, `DashboardService.cs`
- API: `Web/Api/NotificationsController.cs`, `DashboardController.cs`
- Giao diện: `Web/Pages/Index` (dashboard), `Web/Pages/Support/*`, `Web/Pages/Admin/Employees`
- Việc nên làm thêm: gửi email/SMS, biểu đồ chi tiết hơn, báo cáo xuất Excel/PDF

## Chỗ các module dính vào nhau (cần thống nhất khi ghép)

| Module cần | Lấy gì từ | Ở đâu |
|---|---|---|
| 3 Booking | UserId, quyền (Module 1); chỗ đỗ + trạng thái (Module 2) | `BookingService` dùng `ParkingSlots`, gọi `IRealtimeNotifier` |
| 4 Payment | Phiên gửi xe sau check-out (Module 3) | `Invoice` được tạo trong `BookingService.CheckOutAsync` |
| 5 Dashboard | Số liệu của cả 4 module còn lại | `DashboardService` |
| Tất cả | Gửi thông báo cho người dùng | `NotificationService.PushAsync` |

## Review chéo trước mỗi mốc demo

Mốc tuần 6 và tuần 13: mỗi người đọc code Pull Request của người bên cạnh (vòng tròn 1→2→3→4→5→1) và tick vào checklist ở README.
