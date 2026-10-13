# Cơ sở dữ liệu: 27 bảng

Tất cả bảng được khai báo ở `src/SmartParking.Domain` và cấu hình ở `src/SmartParking.Infrastructure/Persistence/AppDbContext.cs`.
Mọi khóa ngoại đều để `DeleteBehavior.Restrict` (không xóa dây chuyền) để SQL Server khỏi báo lỗi "multiple cascade paths".

## Nhóm 1 – Người dùng & phân quyền (Module 1)

| Bảng | Cột chính | Quan hệ |
|---|---|---|
| Users | Id, FullName, Email (unique), PasswordHash, Phone, IsActive, CreatedAt | 1-n UserRoles, 1-n Vehicles, 1-1 Wallet |
| Roles | Id, Name (unique), Description | 1-n UserRoles |
| UserRoles | Id, UserId, RoleId | n-1 Users, n-1 Roles (unique UserId+RoleId) |
| RefreshTokens | Id, UserId, Token, CreatedAt, ExpiresAt, RevokedAt | n-1 Users |
| AuditLogs | Id, UserId (null), Action, Detail, CreatedAt | n-1 Users |
| SystemSettings | Id, Key (unique), Value, Description | |

## Nhóm 2 – Bãi đỗ & thiết bị (Module 2)

| Bảng | Cột chính | Quan hệ |
|---|---|---|
| ParkingLots | Id, Name, Address | 1-n ParkingZones, 1-n Reviews, 1-n Shifts |
| ParkingZones | Id, ParkingLotId, Name, Description | n-1 ParkingLots, 1-n ParkingSlots, 1-n Devices |
| ParkingSlots | Id, ParkingZoneId, Code (unique), Type, Status | n-1 ParkingZones |
| Devices | Id, ParkingZoneId (null), Code (unique), Name, Type, Status, LastSeenAt | n-1 ParkingZones, 1-n SensorLogs |
| SensorLogs | Id, DeviceId, ParkingSlotId, IsOccupied, RecordedAt | n-1 Devices, n-1 ParkingSlots |

`SlotStatus`: Free, Occupied, Reserved, Maintenance. `DeviceType`: Sensor, Camera, Barrier.

## Nhóm 3 – Đặt chỗ & phiên gửi xe (Module 3)

| Bảng | Cột chính | Quan hệ |
|---|---|---|
| Vehicles | Id, UserId (null: khách vãng lai), Plate (unique), Type, Note | n-1 Users |
| Reservations | Id, UserId, VehicleId, ParkingSlotId, StartTime, EndTime, Status, CreatedAt | n-1 Users, Vehicles, ParkingSlots |
| ParkingSessions | Id, VehicleId, ParkingSlotId, ReservationId (null), CheckInTime, CheckOutTime, Status, Fee | n-1 Vehicles, ParkingSlots, Reservations; 1-n Tickets |
| Tickets | Id, ParkingSessionId, Code (unique), Status, IssuedAt | n-1 ParkingSessions |

`ReservationStatus`: Pending, Confirmed, CheckedIn, Completed, Cancelled.

## Nhóm 4 – Thanh toán & giá (Module 4)

| Bảng | Cột chính | Quan hệ |
|---|---|---|
| PricingRules | Id, VehicleType, PricePerHour, MaxPerDay, IsActive | |
| Promotions | Id, Code (unique), Description, DiscountPercent, ValidFrom, ValidTo, IsActive | 1-n Invoices |
| PaymentMethods | Id, Code (unique), Name, IsActive | 1-n Payments |
| Invoices | Id, ParkingSessionId, UserId (null), Subtotal, Discount, Total, PromotionId (null), Status, CreatedAt | n-1 ParkingSessions, Users, Promotions; 1-n Payments |
| Payments | Id, InvoiceId, PaymentMethodId, Amount, Status, Reference, PaidAt | n-1 Invoices, PaymentMethods |
| Wallets | Id, UserId, Balance | 1-1 Users; 1-n WalletTransactions |
| WalletTransactions | Id, WalletId, Type, Amount, Note, CreatedAt | n-1 Wallets |

## Nhóm 5 – Vận hành & hỗ trợ (Module 5)

| Bảng | Cột chính | Quan hệ |
|---|---|---|
| Notifications | Id, UserId, Title, Message, IsRead, CreatedAt | n-1 Users |
| Reviews | Id, UserId, ParkingLotId, Rating, Comment, CreatedAt | n-1 Users, ParkingLots |
| SupportTickets | Id, UserId, Subject, Message, Reply, Status, CreatedAt | n-1 Users |
| Employees | Id, UserId (null), FullName, Position, Phone, IsActive | n-1 Users; 1-n Shifts |
| Shifts | Id, EmployeeId, ParkingLotId (null), StartTime, EndTime, Note | n-1 Employees, ParkingLots |

## Sơ đồ quan hệ rút gọn

```
Users ─┬─< UserRoles >─ Roles
       ├─< Vehicles ─┬─< Reservations >─ ParkingSlots >─ ParkingZones >─ ParkingLots
       │             └─< ParkingSessions ─┬─< Tickets
       │                                  └─< Invoices ─< Payments >─ PaymentMethods
       ├─ Wallets ─< WalletTransactions
       ├─< Notifications, Reviews, SupportTickets, RefreshTokens, AuditLogs
Devices ─< SensorLogs >─ ParkingSlots
Employees ─< Shifts
```
