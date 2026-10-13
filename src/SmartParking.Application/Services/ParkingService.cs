using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Common;
using SmartParking.Domain;

namespace SmartParking.Application.Services;

public class ParkingService
{
    private readonly IAppDbContext _db;
    private readonly IRealtimeNotifier _notifier;

    public ParkingService(IAppDbContext db, IRealtimeNotifier notifier)
    {
        _db = db;
        _notifier = notifier;
    }

    public Task<List<ParkingZone>> GetMapAsync()
        => _db.ParkingZones
            .Include(z => z.ParkingLot)
            .Include(z => z.Slots.OrderBy(s => s.Code))
            .OrderBy(z => z.Name)
            .AsNoTracking()
            .ToListAsync();

    public async Task<Result> AddLotAsync(string name, string address)
    {
        if (string.IsNullOrWhiteSpace(name)) return Result.Fail("Tên bãi không được để trống.");
        _db.ParkingLots.Add(new ParkingLot { Name = name.Trim(), Address = address ?? "" });
        await _db.SaveChangesAsync();
        return Result.Success("Đã thêm bãi xe.");
    }

    public async Task<Result> AddZoneAsync(int lotId, string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name)) return Result.Fail("Tên khu không được để trống.");
        if (!await _db.ParkingLots.AnyAsync(l => l.Id == lotId)) return Result.Fail("Bãi xe không tồn tại.");
        _db.ParkingZones.Add(new ParkingZone { ParkingLotId = lotId, Name = name.Trim(), Description = description ?? "" });
        await _db.SaveChangesAsync();
        return Result.Success("Đã thêm khu.");
    }

    public async Task<Result> AddSlotAsync(int zoneId, string code, VehicleType type)
    {
        code = (code ?? "").Trim().ToUpperInvariant();
        if (code.Length == 0) return Result.Fail("Mã chỗ đỗ không được để trống.");
        if (!await _db.ParkingZones.AnyAsync(z => z.Id == zoneId)) return Result.Fail("Khu không tồn tại.");
        if (await _db.ParkingSlots.AnyAsync(s => s.Code == code)) return Result.Fail("Mã chỗ đỗ đã tồn tại.");
        _db.ParkingSlots.Add(new ParkingSlot { ParkingZoneId = zoneId, Code = code, Type = type });
        await _db.SaveChangesAsync();
        return Result.Success("Đã thêm chỗ " + code);
    }

    public async Task<Result> AddDeviceAsync(int? zoneId, string code, string name, DeviceType type)
    {
        code = (code ?? "").Trim().ToUpperInvariant();
        if (code.Length == 0) return Result.Fail("Mã thiết bị không được để trống.");
        if (await _db.Devices.AnyAsync(d => d.Code == code)) return Result.Fail("Mã thiết bị đã tồn tại.");
        _db.Devices.Add(new Device { ParkingZoneId = zoneId, Code = code, Name = string.IsNullOrWhiteSpace(name) ? code : name, Type = type, LastSeenAt = DateTime.Now });
        await _db.SaveChangesAsync();
        return Result.Success("Đã thêm thiết bị " + code);
    }

    public async Task<Result> SetSlotStatusAsync(int slotId, SlotStatus status)
    {
        var slot = await _db.ParkingSlots.FindAsync(slotId);
        if (slot == null) return Result.Fail("Không tìm thấy chỗ đỗ.");
        if (slot.Status == SlotStatus.Occupied && status == SlotStatus.Maintenance)
            return Result.Fail("Chỗ đang có xe, không thể chuyển sang bảo trì.");

        slot.Status = status;
        await _db.SaveChangesAsync();
        await _notifier.SlotChangedAsync(slot.Code, status.ToString());
        return Result.Success($"Chỗ {slot.Code} chuyển sang {status}.");
    }

    public async Task<Result> ReportSensorAsync(string deviceCode, string slotCode, bool occupied)
    {
        var device = await _db.Devices.FirstOrDefaultAsync(d => d.Code == deviceCode);
        var slot = await _db.ParkingSlots.FirstOrDefaultAsync(s => s.Code == slotCode);
        if (device == null || slot == null) return Result.Fail("Sai mã thiết bị hoặc mã chỗ đỗ.");
        if (slot.Status == SlotStatus.Maintenance) return Result.Fail("Chỗ đang bảo trì.");

        device.LastSeenAt = DateTime.Now;
        device.Status = DeviceStatus.Online;
        _db.SensorLogs.Add(new SensorLog { DeviceId = device.Id, ParkingSlotId = slot.Id, IsOccupied = occupied, RecordedAt = DateTime.Now });

        var newStatus = occupied ? SlotStatus.Occupied : SlotStatus.Free;
        var changed = slot.Status != newStatus;
        slot.Status = newStatus;
        await _db.SaveChangesAsync();

        if (changed) await _notifier.SlotChangedAsync(slot.Code, newStatus.ToString());
        return Result.Success($"Cảm biến {deviceCode}: chỗ {slotCode} {(occupied ? "có xe" : "trống")}.");
    }

    public async Task<Result> SimulateTickAsync()
    {
        var busySlotIds = _db.ParkingSessions.Where(s => s.Status == SessionStatus.Active).Select(s => s.ParkingSlotId);
        var candidates = await _db.ParkingSlots
            .Where(s => (s.Status == SlotStatus.Free || s.Status == SlotStatus.Occupied) && !busySlotIds.Contains(s.Id))
            .ToListAsync();
        if (candidates.Count == 0) return Result.Fail("Không có chỗ nào để giả lập.");

        var slot = candidates[Random.Shared.Next(candidates.Count)];
        var device = await _db.Devices.FirstOrDefaultAsync(d => d.Type == DeviceType.Sensor && d.ParkingZoneId == slot.ParkingZoneId);
        if (device == null) return Result.Fail("Khu này chưa có cảm biến.");

        return await ReportSensorAsync(device.Code, slot.Code, slot.Status == SlotStatus.Free);
    }
}
