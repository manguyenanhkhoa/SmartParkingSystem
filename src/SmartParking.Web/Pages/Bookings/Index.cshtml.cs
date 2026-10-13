using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Services;
using SmartParking.Domain;

namespace SmartParking.Web.Pages.Bookings;

public class BookingsIndexModel : AppPageModel
{
    private readonly IAppDbContext _db;
    private readonly BookingService _booking;

    public BookingsIndexModel(IAppDbContext db, BookingService booking)
    {
        _db = db;
        _booking = booking;
    }

    [BindProperty]
    public int VehicleId { get; set; }

    [BindProperty]
    public int SlotId { get; set; }

    [BindProperty]
    public DateTime Start { get; set; }

    [BindProperty]
    public DateTime End { get; set; }

    public List<Vehicle> MyVehicles { get; private set; } = new();
    public List<ParkingSlot> FreeSlots { get; private set; } = new();
    public List<Reservation> Items { get; private set; } = new();

    public async Task OnGetAsync(int? slotId)
    {
        if (slotId != null) SlotId = slotId.Value;

        var now = DateTime.Now;
        Start = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0).AddHours(1);
        End = Start.AddHours(2);
        await LoadAsync();
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        Flash(await _booking.CreateReservationAsync(CurrentUserId, VehicleId, SlotId, Start, End));
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostCancelAsync(int id)
    {
        Flash(await _booking.CancelReservationAsync(id, CurrentUserId, IsStaff));
        return RedirectToPage();
    }

    private async Task LoadAsync()
    {
        MyVehicles = await _db.Vehicles
            .Where(v => v.UserId == CurrentUserId)
            .OrderBy(v => v.Plate)
            .AsNoTracking()
            .ToListAsync();

        FreeSlots = await _db.ParkingSlots
            .Include(s => s.ParkingZone)
            .Where(s => s.Status == SlotStatus.Free)
            .OrderBy(s => s.Code)
            .AsNoTracking()
            .ToListAsync();

        var query = _db.Reservations
            .Include(r => r.Vehicle)
            .Include(r => r.ParkingSlot)
            .Include(r => r.User)
            .AsQueryable();
        if (!IsStaff) query = query.Where(r => r.UserId == CurrentUserId);

        Items = await query.OrderByDescending(r => r.CreatedAt).Take(30).AsNoTracking().ToListAsync();
    }
}
