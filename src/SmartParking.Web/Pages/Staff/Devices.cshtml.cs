using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Domain;

namespace SmartParking.Web.Pages.Staff;

public class DevicesModel : AppPageModel
{
    private readonly IAppDbContext _db;

    public DevicesModel(IAppDbContext db) => _db = db;

    [BindProperty(SupportsGet = true)]
    public int? ZoneId { get; set; }

    public List<ParkingZone> Zones { get; private set; } = new();
    public string ZoneName { get; private set; } = "Chưa chọn khu";
    public Device? Camera { get; private set; }
    public List<SlotView> Slots { get; private set; } = new();
    public int FreeCount => Slots.Count(x => x.State == "FREE");
    public int ReservedCount => Slots.Count(x => x.State == "RESERVED");
    public int OccupiedBookedCount => Slots.Count(x => x.State == "OCCUPIED");
    public int UnbookedCount => Slots.Count(x => x.State == "UNBOOKED");
    public int MaintenanceCount => Slots.Count(x => x.State == "MAINTENANCE");
    public DateTime UpdatedAt { get; private set; } = DateTime.Now;

    public sealed class SlotView
    {
        public int Id { get; init; }
        public string Code { get; init; } = "";
        public string State { get; init; } = "FREE";
        public string StateText { get; init; } = "Trống";
        public string? Plate { get; init; }
        public bool HasReservation { get; init; }
    }

    public async Task OnGetAsync()
    {
        Zones = await _db.ParkingZones
            .OrderBy(z => z.Name)
            .AsNoTracking()
            .ToListAsync();

        var zone = ZoneId.HasValue
            ? Zones.FirstOrDefault(z => z.Id == ZoneId.Value)
            : Zones.FirstOrDefault();

        if (zone == null) return;

        ZoneId = zone.Id;
        ZoneName = zone.Name;

        Camera = await _db.Devices
            .Where(d => d.ParkingZoneId == zone.Id && d.Type == DeviceType.Camera)
            .OrderBy(d => d.Code)
            .AsNoTracking()
            .FirstOrDefaultAsync();

        var slots = await _db.ParkingSlots
            .Where(s => s.ParkingZoneId == zone.Id)
            .OrderBy(s => s.Code)
            .AsNoTracking()
            .ToListAsync();

        var activeSessions = await _db.ParkingSessions
            .Where(s => s.Status == SessionStatus.Active && s.ParkingSlot.ParkingZoneId == zone.Id)
            .Include(s => s.Vehicle)
            .AsNoTracking()
            .ToListAsync();

        var now = DateTime.Now;
        var activeReservations = await _db.Reservations
            .Where(r => r.ParkingSlot.ParkingZoneId == zone.Id
                && (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Confirmed)
                && r.StartTime <= now && r.EndTime >= now)
            .AsNoTracking()
            .ToListAsync();

        foreach (var slot in slots)
        {
            var session = activeSessions.FirstOrDefault(s => s.ParkingSlotId == slot.Id);
            var reservation = activeReservations.FirstOrDefault(r => r.ParkingSlotId == slot.Id);

            var state = slot.Status switch
            {
                SlotStatus.Maintenance => ("MAINTENANCE", "Bảo trì"),
                SlotStatus.Reserved when session == null => ("RESERVED", "Đã đặt · Chưa đến"),
                SlotStatus.Occupied when session?.ReservationId == null => ("UNBOOKED", "Có xe · Chưa đặt"),
                SlotStatus.Occupied => ("OCCUPIED", "Có xe · Đã đặt"),
                _ when reservation != null => ("RESERVED", "Đã đặt · Chưa đến"),
                _ => ("FREE", "Trống")
            };

            Slots.Add(new SlotView
            {
                Id = slot.Id,
                Code = slot.Code,
                State = state.Item1,
                StateText = state.Item2,
                Plate = session?.Vehicle?.Plate,
                HasReservation = reservation != null || session?.ReservationId != null
            });
        }

        UpdatedAt = DateTime.Now;
    }
}
