using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Services;
using SmartParking.Domain;
using SmartParking.Web.Helpers;

namespace SmartParking.Web.Pages.Staff;

public class SessionsModel : AppPageModel
{
    private readonly IAppDbContext _db;
    private readonly BookingService _booking;

    public SessionsModel(IAppDbContext db, BookingService booking)
    {
        _db = db;
        _booking = booking;
    }

    [BindProperty]
    public string WalkPlate { get; set; } = "";

    [BindProperty]
    public VehicleType WalkType { get; set; }

    [BindProperty]
    public int WalkSlotId { get; set; }

    public List<Reservation> Reservations { get; private set; } = new();
    public List<ParkingSession> ActiveSessions { get; private set; } = new();
    public List<ParkingSlot> FreeSlots { get; private set; } = new();
    public List<Ticket> RecentTickets { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Reservations = await _db.Reservations
            .Include(r => r.User).Include(r => r.Vehicle).Include(r => r.ParkingSlot)
            .Where(r => r.Status == ReservationStatus.Confirmed)
            .OrderBy(r => r.StartTime)
            .AsNoTracking()
            .ToListAsync();

        ActiveSessions = await _db.ParkingSessions
            .Include(s => s.Vehicle).Include(s => s.ParkingSlot).Include(s => s.Tickets)
            .Where(s => s.Status == SessionStatus.Active)
            .OrderBy(s => s.CheckInTime)
            .AsNoTracking()
            .ToListAsync();

        FreeSlots = await _db.ParkingSlots
            .Include(s => s.ParkingZone)
            .Where(s => s.Status == SlotStatus.Free)
            .OrderBy(s => s.Code)
            .AsNoTracking()
            .ToListAsync();

        RecentTickets = await _db.Tickets
            .Include(t => t.ParkingSession).ThenInclude(s => s.Vehicle)
            .OrderByDescending(t => t.IssuedAt)
            .Take(10)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostCheckInReservationAsync(int id)
    {
        Flash(await _booking.CheckInReservationAsync(id));
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostWalkInAsync()
    {
        Flash(await _booking.CheckInWalkInAsync(WalkPlate, WalkType, WalkSlotId));
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostCheckOutAsync(int id)
    {
        var result = await _booking.CheckOutAsync(id);
        if (result.Ok)
            FlashOk($"Check-out thành công. Phí gửi xe: {Ui.Money(result.Value!.Total)} (hóa đơn #{result.Value.Id}). Vào mục Hóa đơn & thanh toán để thu tiền.");
        else
            FlashError(result.Message);
        return RedirectToPage();
    }
}
