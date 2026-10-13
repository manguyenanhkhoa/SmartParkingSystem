using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Services;
using SmartParking.Domain;

namespace SmartParking.Web.Pages.Staff;

public class ManageParkingModel : AppPageModel
{
    private readonly IAppDbContext _db;
    private readonly ParkingService _parking;

    public ManageParkingModel(IAppDbContext db, ParkingService parking)
    {
        _db = db;
        _parking = parking;
    }

    public class LotInput
    {
        public string Name { get; set; } = "";
        public string Address { get; set; } = "";
    }

    public class ZoneInput
    {
        public int LotId { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
    }

    public class SlotInput
    {
        public int ZoneId { get; set; }
        public string Code { get; set; } = "";
        public VehicleType Type { get; set; }
    }

    [BindProperty]
    public LotInput NewLot { get; set; } = new();

    [BindProperty]
    public ZoneInput NewZone { get; set; } = new();

    [BindProperty]
    public SlotInput NewSlot { get; set; } = new();

    public List<ParkingLot> Lots { get; private set; } = new();
    public List<ParkingZone> Zones { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Lots = await _db.ParkingLots.OrderBy(l => l.Id).AsNoTracking().ToListAsync();
        Zones = await _db.ParkingZones
            .Include(z => z.ParkingLot)
            .Include(z => z.Slots.OrderBy(s => s.Code))
            .OrderBy(z => z.Name)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostAddLotAsync()
    {
        Flash(await _parking.AddLotAsync(NewLot.Name, NewLot.Address));
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAddZoneAsync()
    {
        Flash(await _parking.AddZoneAsync(NewZone.LotId, NewZone.Name, NewZone.Description));
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAddSlotAsync()
    {
        Flash(await _parking.AddSlotAsync(NewSlot.ZoneId, NewSlot.Code, NewSlot.Type));
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostSetStatusAsync(int id, SlotStatus status)
    {
        Flash(await _parking.SetSlotStatusAsync(id, status));
        return RedirectToPage();
    }
}
