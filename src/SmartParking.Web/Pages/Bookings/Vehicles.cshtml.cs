using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Services;
using SmartParking.Domain;

namespace SmartParking.Web.Pages.Bookings;

public class VehiclesModel : AppPageModel
{
    private readonly IAppDbContext _db;
    private readonly BookingService _booking;

    public VehiclesModel(IAppDbContext db, BookingService booking)
    {
        _db = db;
        _booking = booking;
    }

    [BindProperty]
    public string Plate { get; set; } = "";

    [BindProperty]
    public VehicleType Type { get; set; }

    [BindProperty]
    public string? Note { get; set; }

    public List<Vehicle> Items { get; private set; } = new();

    public async Task OnGetAsync() => await LoadAsync();

    public async Task<IActionResult> OnPostAddAsync()
    {
        Flash(await _booking.AddVehicleAsync(CurrentUserId, Plate, Type, Note));
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        Flash(await _booking.DeleteVehicleAsync(CurrentUserId, id));
        return RedirectToPage();
    }

    private async Task LoadAsync()
    {
        Items = await _db.Vehicles.Where(v => v.UserId == CurrentUserId).OrderBy(v => v.Plate).AsNoTracking().ToListAsync();
    }
}
