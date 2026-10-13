using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Services;
using SmartParking.Web.Extensions;

namespace SmartParking.Web.Api;

public record CreateReservationRequest(int VehicleId, int SlotId, DateTime StartTime, DateTime EndTime);

[ApiController]
[Route("api/reservations")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class ReservationsController : ControllerBase
{
    private readonly IAppDbContext _db;
    private readonly BookingService _booking;

    public ReservationsController(IAppDbContext db, BookingService booking)
    {
        _db = db;
        _booking = booking;
    }

    [HttpGet]
    public async Task<IActionResult> Mine()
    {
        var userId = User.GetUserId()!.Value;
        var items = await _db.Reservations
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new
            {
                r.Id,
                Plate = r.Vehicle.Plate,
                Slot = r.ParkingSlot.Code,
                r.StartTime,
                r.EndTime,
                Status = r.Status.ToString()
            })
            .ToListAsync();
        return Ok(items);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateReservationRequest request)
        => this.ToResponse(await _booking.CreateReservationAsync(User.GetUserId()!.Value, request.VehicleId, request.SlotId, request.StartTime, request.EndTime));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Cancel(int id)
        => this.ToResponse(await _booking.CancelReservationAsync(id, User.GetUserId()!.Value, User.IsStaff()));
}
