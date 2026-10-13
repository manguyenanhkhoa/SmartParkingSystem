using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Services;
using SmartParking.Domain;

namespace SmartParking.Web.Pages.Staff;

public class DevicesModel : AppPageModel
{
    private readonly IAppDbContext _db;
    private readonly ParkingService _parking;

    public DevicesModel(IAppDbContext db, ParkingService parking)
    {
        _db = db;
        _parking = parking;
    }

    public class DeviceInput
    {
        public int? ZoneId { get; set; }
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        public DeviceType Type { get; set; }
    }

    [BindProperty]
    public DeviceInput NewDevice { get; set; } = new();

    [BindProperty]
    public string ReportDeviceCode { get; set; } = "";

    [BindProperty]
    public string ReportSlotCode { get; set; } = "";

    [BindProperty]
    public bool ReportOccupied { get; set; }

    public List<Device> Devices { get; private set; } = new();
    public List<ParkingZone> Zones { get; private set; } = new();
    public List<string> SlotCodes { get; private set; } = new();
    public List<SensorLog> Logs { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Devices = await _db.Devices.Include(d => d.ParkingZone).OrderBy(d => d.Code).AsNoTracking().ToListAsync();
        Zones = await _db.ParkingZones.OrderBy(z => z.Name).AsNoTracking().ToListAsync();
        SlotCodes = await _db.ParkingSlots.OrderBy(s => s.Code).Select(s => s.Code).ToListAsync();
        Logs = await _db.SensorLogs
            .Include(l => l.Device).Include(l => l.ParkingSlot)
            .OrderByDescending(l => l.RecordedAt)
            .Take(15)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostAddAsync()
    {
        Flash(await _parking.AddDeviceAsync(NewDevice.ZoneId, NewDevice.Code, NewDevice.Name, NewDevice.Type));
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostReportAsync()
    {
        Flash(await _parking.ReportSensorAsync(ReportDeviceCode, ReportSlotCode, ReportOccupied));
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostSimulateAsync()
    {
        Flash(await _parking.SimulateTickAsync());
        return RedirectToPage();
    }
}
