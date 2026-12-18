
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Services;
using SmartParking.Domain;

namespace SmartParking.Web.Pages.Staff;

public class ManageParkingModel : AppPageModel {
    private readonly IAppDbContext _db;
    private readonly ParkingService _parking;

    public ManageParkingModel(IAppDbContext db, ParkingService parking) {
        _db = db;
        _parking = parking;
    }

    public class LotInput {
        public string Name { get; set; } = "";
        public string Address { get; set; } = "";
    }

    public class EditLotInput {
        public string Name { get; set; } = "";
        public string Address { get; set; } = "";
    }

    public class ZoneInput {
        public int LotId { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
    }

    public class SlotInput {
        public int ZoneId { get; set; }
        public string Code { get; set; } = "";
        public VehicleType Type { get; set; }
    }

    [BindProperty]
    public LotInput NewLot { get; set; } = new();

    [BindProperty]
    public EditLotInput EditLot { get; set; } = new();

    [BindProperty]
    public ZoneInput NewZone { get; set; } = new();

    [BindProperty]
    public SlotInput NewSlot { get; set; } = new();

    public List<ParkingLot> Lots { get; private set; } = new();
    public List<ParkingZone> Zones { get; private set; } = new();

    public bool IsAdmin => User.IsInRole(RoleNames.Admin);

    public async Task OnGetAsync() {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync() {
        Lots = await _db.ParkingLots
            .OrderBy(l => l.Id)
            .AsNoTracking()
            .ToListAsync();

        Zones = await _db.ParkingZones
            .Include(z => z.ParkingLot)
            .Include(z => z.Slots.OrderBy(s => s.Code))
            .OrderBy(z => z.Name)
            .AsNoTracking()
            .ToListAsync();
    }

    // ADMIN: Thêm bãi xe
    public async Task<IActionResult> OnPostAddLotAsync() {
        if (!IsAdmin)
            return Forbid();

        if (string.IsNullOrWhiteSpace(NewLot.Name)) {
            TempData["ErrorMessage"] = "Tên bãi xe không được để trống.";
            return RedirectToPage();
        }

        Flash(await _parking.AddLotAsync(
            NewLot.Name.Trim(),
            NewLot.Address?.Trim() ?? ""));

        return RedirectToPage();
    }

    // ADMIN: Sửa bãi xe
    public async Task<IActionResult> OnPostEditLotAsync(int id) {
        if (!IsAdmin)
            return Forbid();

        if (string.IsNullOrWhiteSpace(EditLot.Name)) {
            TempData["ErrorMessage"] = "Tên bãi xe không được để trống.";
            return RedirectToPage();
        }

        var lot = await _db.ParkingLots
            .FirstOrDefaultAsync(l => l.Id == id);

        if (lot == null) {
            TempData["ErrorMessage"] = "Không tìm thấy bãi xe.";
            return RedirectToPage();
        }

        lot.Name = EditLot.Name.Trim();
        lot.Address = EditLot.Address?.Trim() ?? "";

        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = "Cập nhật bãi xe thành công.";

        return RedirectToPage();
    }

    // ADMIN: Xóa bãi xe
    public async Task<IActionResult> OnPostDeleteLotAsync(int id) {
        if (!IsAdmin)
            return Forbid();

        var lot = await _db.ParkingLots
            .Include(l => l.Zones)
                .ThenInclude(z => z.Slots)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (lot == null) {
            TempData["Error"] = "Không tìm thấy bãi xe cần xóa.";
            return RedirectToPage();
        }

        // Kiểm tra bãi còn xe đang đỗ hay không
        var hasOccupiedSlot = lot.Zones
            .SelectMany(z => z.Slots)
            .Any(s => s.Status == SlotStatus.Occupied);

        if (hasOccupiedSlot) {
            TempData["Error"] =
                $"Không thể xóa bãi xe \"{lot.Name}\" vì vẫn còn xe đang đỗ.";

            return RedirectToPage();
        }

        try {
            // Chỉ xóa các chỗ và khu thuộc bãi sau khi đã xác nhận không còn xe.
            foreach (var zone in lot.Zones) {
                _db.ParkingSlots.RemoveRange(zone.Slots);
            }

            _db.ParkingZones.RemoveRange(lot.Zones);
            _db.ParkingLots.Remove(lot);

            await _db.SaveChangesAsync();

            TempData["Success"] =
                $"Đã xóa bãi xe \"{lot.Name}\" thành công.";
        }
        catch (DbUpdateException) {
            TempData["Error"] =
                "Không thể xóa bãi xe vẫn đang được sử dụng hoặc có lịch sử đặt.";
        }

        return RedirectToPage();
    }

    // STAFF / ADMIN: Thêm khu
    public async Task<IActionResult> OnPostAddZoneAsync() {
        Flash(await _parking.AddZoneAsync(
            NewZone.LotId,
            NewZone.Name,
            NewZone.Description));

        return RedirectToPage();
    }

    // STAFF / ADMIN: Thêm ô đỗ
    public async Task<IActionResult> OnPostAddSlotAsync() {
        Flash(await _parking.AddSlotAsync(
            NewSlot.ZoneId,
            NewSlot.Code,
            NewSlot.Type));

        return RedirectToPage();
    }

    // STAFF / ADMIN: Cập nhật trạng thái ô
    public async Task<IActionResult> OnPostSetStatusAsync(
        int id,
        SlotStatus status) {
        Flash(await _parking.SetSlotStatusAsync(id, status));

        return RedirectToPage();
    }
}
