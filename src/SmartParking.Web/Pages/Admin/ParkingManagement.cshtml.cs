using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Domain;

namespace SmartParking.Web.Pages.Admin;

public class ParkingManagementModel : AppPageModel
{
    private readonly IAppDbContext _db;

    public ParkingManagementModel(IAppDbContext db) => _db = db;

    [BindProperty] public int Id { get; set; }
    [BindProperty] public string Name { get; set; } = "";
    [BindProperty] public string Address { get; set; } = "";
    [BindProperty] public int LotId { get; set; }
    [BindProperty] public int ZoneId { get; set; }
    [BindProperty] public string Description { get; set; } = "";
    [BindProperty] public string Code { get; set; } = "";
    [BindProperty] public VehicleType VehicleType { get; set; }

    public List<ParkingLot> Lots { get; private set; } = new();
    public List<ParkingZone> Zones { get; private set; } = new();

    public async Task OnGetAsync() => await LoadAsync();

    private async Task LoadAsync()
    {
        Lots = await _db.ParkingLots.OrderBy(x => x.Name).AsNoTracking().ToListAsync();
        Zones = await _db.ParkingZones
            .Include(x => x.ParkingLot)
            .Include(x => x.Slots.OrderBy(s => s.Code))
            .OrderBy(x => x.ParkingLot.Name).ThenBy(x => x.Name)
            .AsNoTracking().ToListAsync();
    }

    public async Task<IActionResult> OnPostAddLotAsync()
    {
        if (string.IsNullOrWhiteSpace(Name)) return Fail("Tên bãi không được để trống.");
        _db.ParkingLots.Add(new ParkingLot { Name = Name.Trim(), Address = Address.Trim() });
        await _db.SaveChangesAsync();
        FlashOk("Đã thêm bãi xe.");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostEditLotAsync()
    {
        var lot = await _db.ParkingLots.FindAsync(Id);
        if (lot == null) return Fail("Không tìm thấy bãi xe.");
        if (string.IsNullOrWhiteSpace(Name)) return Fail("Tên bãi không được để trống.");
        lot.Name = Name.Trim(); lot.Address = Address.Trim();
        await _db.SaveChangesAsync();
        FlashOk("Đã cập nhật bãi xe.");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteLotAsync()
    {
        var lot = await _db.ParkingLots.FindAsync(Id);
        if (lot == null) return Fail("Không tìm thấy bãi xe.");
        if (await _db.ParkingZones.AnyAsync(x => x.ParkingLotId == Id))
            return Fail("Không thể xóa bãi còn khu vực. Hãy xóa hoặc chuyển các khu trước.");
        _db.ParkingLots.Remove(lot);
        await _db.SaveChangesAsync();
        FlashOk("Đã xóa bãi xe.");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAddZoneAsync()
    {
        if (string.IsNullOrWhiteSpace(Name)) return Fail("Tên khu không được để trống.");
        if (!await _db.ParkingLots.AnyAsync(x => x.Id == LotId)) return Fail("Bãi xe không hợp lệ.");
        _db.ParkingZones.Add(new ParkingZone { ParkingLotId = LotId, Name = Name.Trim(), Description = Description.Trim() });
        await _db.SaveChangesAsync();
        FlashOk("Đã thêm khu vực.");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostEditZoneAsync()
    {
        var zone = await _db.ParkingZones.FindAsync(Id);
        if (zone == null) return Fail("Không tìm thấy khu vực.");
        if (string.IsNullOrWhiteSpace(Name)) return Fail("Tên khu không được để trống.");
        if (!await _db.ParkingLots.AnyAsync(x => x.Id == LotId)) return Fail("Bãi xe không hợp lệ.");
        zone.ParkingLotId = LotId; zone.Name = Name.Trim(); zone.Description = Description.Trim();
        await _db.SaveChangesAsync();
        FlashOk("Đã cập nhật khu vực.");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteZoneAsync()
    {
        var zone = await _db.ParkingZones.FindAsync(Id);
        if (zone == null) return Fail("Không tìm thấy khu vực.");
        if (await _db.ParkingSlots.AnyAsync(x => x.ParkingZoneId == Id) || await _db.Devices.AnyAsync(x => x.ParkingZoneId == Id))
            return Fail("Khu vực còn ô đỗ hoặc thiết bị. Hãy xử lý các dữ liệu này trước.");
        _db.ParkingZones.Remove(zone);
        await _db.SaveChangesAsync();
        FlashOk("Đã xóa khu vực.");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAddSlotAsync()
    {
        Code = (Code ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(Code)) return Fail("Mã ô đỗ không được để trống.");
        if (!await _db.ParkingZones.AnyAsync(x => x.Id == ZoneId)) return Fail("Khu vực không hợp lệ.");
        if (await _db.ParkingSlots.AnyAsync(x => x.Code == Code)) return Fail("Mã ô đỗ đã tồn tại.");
        _db.ParkingSlots.Add(new ParkingSlot { ParkingZoneId = ZoneId, Code = Code, Type = VehicleType });
        await _db.SaveChangesAsync();
        FlashOk("Đã thêm ô đỗ.");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostEditSlotAsync()
    {
        var slot = await _db.ParkingSlots.FindAsync(Id);
        if (slot == null) return Fail("Không tìm thấy ô đỗ.");
        Code = (Code ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(Code)) return Fail("Mã ô đỗ không được để trống.");
        if (!await _db.ParkingZones.AnyAsync(x => x.Id == ZoneId)) return Fail("Khu vực không hợp lệ.");
        if (await _db.ParkingSlots.AnyAsync(x => x.Id != Id && x.Code == Code)) return Fail("Mã ô đỗ đã tồn tại.");
        slot.ParkingZoneId = ZoneId; slot.Code = Code; slot.Type = VehicleType;
        await _db.SaveChangesAsync();
        FlashOk("Đã cập nhật ô đỗ.");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteSlotAsync()
    {
        var slot = await _db.ParkingSlots.FindAsync(Id);
        if (slot == null) return Fail("Không tìm thấy ô đỗ.");
        if (slot.Status == SlotStatus.Occupied ||
            await _db.Reservations.AnyAsync(x => x.ParkingSlotId == Id) ||
            await _db.ParkingSessions.AnyAsync(x => x.ParkingSlotId == Id) ||
            await _db.SensorLogs.AnyAsync(x => x.ParkingSlotId == Id))
            return Fail("Ô đỗ đang có xe hoặc đã có lịch sử đặt chỗ/phiên gửi xe/cảm biến. Không thể xóa để bảo toàn dữ liệu.");
        _db.ParkingSlots.Remove(slot);
        await _db.SaveChangesAsync();
        FlashOk("Đã xóa ô đỗ.");
        return RedirectToPage();
    }

    private IActionResult Fail(string message)
    {
        FlashError(message);
        return RedirectToPage();
    }
}
