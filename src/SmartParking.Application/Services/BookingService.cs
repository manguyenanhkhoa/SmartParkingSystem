using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Common;
using SmartParking.Domain;

namespace SmartParking.Application.Services;

public class BookingService
{
    private readonly IAppDbContext _db;
    private readonly IRealtimeNotifier _notifier;
    private readonly NotificationService _notifications;

    public BookingService(IAppDbContext db, IRealtimeNotifier notifier, NotificationService notifications)
    {
        _db = db;
        _notifier = notifier;
        _notifications = notifications;
    }

    public async Task<Result> AddVehicleAsync(int userId, string plate, VehicleType type, string? note)
    {
        plate = (plate ?? "").Trim().ToUpperInvariant();
        if (plate.Length < 5) return Result.Fail("Biển số không hợp lệ.");
        if (await _db.Vehicles.AnyAsync(v => v.Plate == plate)) return Result.Fail("Biển số này đã được đăng ký.");

        _db.Vehicles.Add(new Vehicle { UserId = userId, Plate = plate, Type = type, Note = note });
        await _db.SaveChangesAsync();
        return Result.Success("Đã thêm xe " + plate);
    }

    public async Task<Result> DeleteVehicleAsync(int userId, int vehicleId)
    {
        var vehicle = await _db.Vehicles.FirstOrDefaultAsync(v => v.Id == vehicleId && v.UserId == userId);
        if (vehicle == null) return Result.Fail("Không tìm thấy xe.");

        var used = await _db.Reservations.AnyAsync(r => r.VehicleId == vehicleId)
                   || await _db.ParkingSessions.AnyAsync(s => s.VehicleId == vehicleId);
        if (used) return Result.Fail("Xe đã có lịch sử đặt chỗ hoặc gửi xe nên không thể xóa.");

        _db.Vehicles.Remove(vehicle);
        await _db.SaveChangesAsync();
        return Result.Success("Đã xóa xe.");
    }

    public async Task<Result> CreateReservationAsync(int userId, int vehicleId, int slotId, DateTime start, DateTime end)
    {
        if (end <= start) return Result.Fail("Giờ kết thúc phải sau giờ bắt đầu.");
        if (start < DateTime.Now.AddMinutes(-5)) return Result.Fail("Giờ bắt đầu không được ở quá khứ.");

        var maxSetting = await _db.SystemSettings.FirstOrDefaultAsync(s => s.Key == "Reservation.MaxHours");
        var maxHours = int.TryParse(maxSetting?.Value, out var parsed) ? parsed : 12;
        if ((end - start).TotalHours > maxHours) return Result.Fail($"Mỗi lần đặt tối đa {maxHours} giờ.");

        var vehicle = await _db.Vehicles.FirstOrDefaultAsync(v => v.Id == vehicleId && v.UserId == userId);
        if (vehicle == null) return Result.Fail("Bạn chưa chọn xe hợp lệ.");

        var slot = await _db.ParkingSlots.FirstOrDefaultAsync(s => s.Id == slotId);
        if (slot == null) return Result.Fail("Không tìm thấy chỗ đỗ.");
        if (slot.Status != SlotStatus.Free) return Result.Fail($"Chỗ {slot.Code} hiện không còn trống.");
        if (slot.Type != vehicle.Type) return Result.Fail("Loại xe không khớp với loại chỗ đỗ.");

        var overlap = await _db.Reservations.AnyAsync(r =>
            r.ParkingSlotId == slotId
            && (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Confirmed)
            && r.StartTime < end && start < r.EndTime);
        if (overlap) return Result.Fail("Khung giờ này đã có người đặt.");

        _db.Reservations.Add(new Reservation
        {
            UserId = userId,
            VehicleId = vehicleId,
            ParkingSlotId = slotId,
            StartTime = start,
            EndTime = end,
            Status = ReservationStatus.Confirmed
        });
        slot.Status = SlotStatus.Reserved;
        await _db.SaveChangesAsync();

        await _notifier.SlotChangedAsync(slot.Code, SlotStatus.Reserved.ToString());
        await _notifications.PushAsync(userId, "Đặt chỗ thành công", $"Chỗ {slot.Code} cho xe {vehicle.Plate} từ {start:dd/MM HH:mm} đến {end:dd/MM HH:mm}.");
        return Result.Success($"Đã đặt chỗ {slot.Code}.");
    }

    public async Task<Result> CancelReservationAsync(int reservationId, int userId, bool isStaff)
    {
        var reservation = await _db.Reservations.Include(r => r.ParkingSlot).FirstOrDefaultAsync(r => r.Id == reservationId);
        if (reservation == null) return Result.Fail("Không tìm thấy đặt chỗ.");
        if (!isStaff && reservation.UserId != userId) return Result.Fail("Bạn không có quyền hủy đặt chỗ này.");
        if (reservation.Status != ReservationStatus.Pending && reservation.Status != ReservationStatus.Confirmed)
            return Result.Fail("Đặt chỗ này không thể hủy.");

        reservation.Status = ReservationStatus.Cancelled;
        if (reservation.ParkingSlot.Status == SlotStatus.Reserved) reservation.ParkingSlot.Status = SlotStatus.Free;
        await _db.SaveChangesAsync();

        await _notifier.SlotChangedAsync(reservation.ParkingSlot.Code, reservation.ParkingSlot.Status.ToString());
        await _notifications.PushAsync(reservation.UserId, "Đã hủy đặt chỗ", $"Đặt chỗ #{reservation.Id} đã được hủy.");
        return Result.Success("Đã hủy đặt chỗ.");
    }

    public async Task<Result> CheckInReservationAsync(int reservationId)
    {
        var reservation = await _db.Reservations
            .Include(r => r.ParkingSlot)
            .Include(r => r.Vehicle)
            .FirstOrDefaultAsync(r => r.Id == reservationId);
        if (reservation == null || reservation.Status != ReservationStatus.Confirmed)
            return Result.Fail("Đặt chỗ không tồn tại hoặc chưa ở trạng thái đã xác nhận.");

        if (await _db.ParkingSessions.AnyAsync(s => s.VehicleId == reservation.VehicleId && s.Status == SessionStatus.Active))
            return Result.Fail("Xe này đang trong bãi.");

        var session = StartSession(reservation.Vehicle, reservation.ParkingSlot, reservation.Id);
        reservation.Status = ReservationStatus.CheckedIn;
        await _db.SaveChangesAsync();

        await _notifier.SlotChangedAsync(reservation.ParkingSlot.Code, SlotStatus.Occupied.ToString());
        await _notifications.PushAsync(reservation.UserId, "Check-in thành công", $"Xe {reservation.Vehicle.Plate} đã vào chỗ {reservation.ParkingSlot.Code}.");
        return Result.Success($"Check-in {reservation.Vehicle.Plate} tại {reservation.ParkingSlot.Code}. Vé: {session.Tickets[0].Code}");
    }

    public async Task<Result> CheckInWalkInAsync(string plate, VehicleType type, int slotId)
    {
        plate = (plate ?? "").Trim().ToUpperInvariant();
        if (plate.Length < 5) return Result.Fail("Biển số không hợp lệ.");

        var slot = await _db.ParkingSlots.FirstOrDefaultAsync(s => s.Id == slotId);
        if (slot == null || slot.Status != SlotStatus.Free) return Result.Fail("Chỗ đỗ không còn trống.");
        if (slot.Type != type) return Result.Fail("Loại xe không khớp loại chỗ đỗ.");

        var vehicle = await _db.Vehicles.FirstOrDefaultAsync(v => v.Plate == plate);
        if (vehicle == null)
        {
            vehicle = new Vehicle { Plate = plate, Type = type };
            _db.Vehicles.Add(vehicle);
        }
        else
        {
            if (vehicle.Type != type) return Result.Fail("Biển số này đã đăng ký với loại xe khác.");
            if (await _db.ParkingSessions.AnyAsync(s => s.VehicleId == vehicle.Id && s.Status == SessionStatus.Active))
                return Result.Fail("Xe này đang trong bãi.");
        }

        var session = StartSession(vehicle, slot, null);
        await _db.SaveChangesAsync();

        await _notifier.SlotChangedAsync(slot.Code, SlotStatus.Occupied.ToString());
        return Result.Success($"Check-in {plate} tại {slot.Code}. Vé: {session.Tickets[0].Code}");
    }

    public async Task<Result<Invoice>> CheckOutAsync(int sessionId)
    {
        var session = await _db.ParkingSessions
            .Include(s => s.Vehicle)
            .Include(s => s.ParkingSlot)
            .Include(s => s.Tickets)
            .Include(s => s.Reservation)
            .FirstOrDefaultAsync(s => s.Id == sessionId);
        if (session == null || session.Status != SessionStatus.Active)
            return Result<Invoice>.Fail("Phiên gửi xe không tồn tại hoặc đã kết thúc.");

        var rule = await _db.PricingRules.FirstOrDefaultAsync(p => p.VehicleType == session.Vehicle.Type && p.IsActive);
        if (rule == null) return Result<Invoice>.Fail("Chưa có bảng giá cho loại xe này.");

        var now = DateTime.Now;
        session.CheckOutTime = now;
        session.Status = SessionStatus.Completed;
        session.Fee = PricingCalculator.Calculate(rule.PricePerHour, rule.MaxPerDay, session.CheckInTime, now);
        session.ParkingSlot.Status = SlotStatus.Free;
        foreach (var ticket in session.Tickets) ticket.Status = TicketStatus.Used;
        if (session.Reservation != null) session.Reservation.Status = ReservationStatus.Completed;

        var invoice = new Invoice
        {
            ParkingSession = session,
            UserId = session.Vehicle.UserId,
            Subtotal = session.Fee,
            Discount = 0,
            Total = session.Fee,
            Status = InvoiceStatus.Unpaid,
            CreatedAt = now
        };
        _db.Invoices.Add(invoice);
        await _db.SaveChangesAsync();

        await _notifier.SlotChangedAsync(session.ParkingSlot.Code, SlotStatus.Free.ToString());
        if (invoice.UserId != null)
            await _notifications.PushAsync(invoice.UserId.Value, "Check-out", $"Xe {session.Vehicle.Plate} đã ra bãi. Hóa đơn #{invoice.Id}: {invoice.Total:N0}đ.");

        return Result<Invoice>.Success(invoice, "Check-out thành công.");
    }

    private ParkingSession StartSession(Vehicle vehicle, ParkingSlot slot, int? reservationId)
    {
        slot.Status = SlotStatus.Occupied;
        var session = new ParkingSession
        {
            Vehicle = vehicle,
            ParkingSlot = slot,
            ReservationId = reservationId,
            CheckInTime = DateTime.Now,
            Status = SessionStatus.Active
        };
        session.Tickets.Add(new Ticket
        {
            Code = "TK-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
            Status = TicketStatus.Active,
            IssuedAt = DateTime.Now
        });
        _db.ParkingSessions.Add(session);
        return session;
    }
}
