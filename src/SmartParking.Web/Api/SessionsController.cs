using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Services;
using SmartParking.Domain;
using SmartParking.Web.Extensions;

namespace SmartParking.Web.Api;

public record WalkInRequest(string Plate, VehicleType Type, int SlotId);

[ApiController]
[Route("api/sessions")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Staff")]
public class SessionsController : ControllerBase
{
    private readonly IAppDbContext _db;
    private readonly BookingService _booking;

    public SessionsController(IAppDbContext db, BookingService booking)
    {
        _db = db;
        _booking = booking;
    }

    [HttpGet("active")]
    public async Task<IActionResult> Active()
    {
        var items = await _db.ParkingSessions
            .Where(s => s.Status == SessionStatus.Active)
            .OrderBy(s => s.CheckInTime)
            .Select(s => new { s.Id, Plate = s.Vehicle.Plate, Slot = s.ParkingSlot.Code, s.CheckInTime })
            .ToListAsync();
        return Ok(items);
    }

    [HttpPost("check-in/reservation/{reservationId:int}")]
    public async Task<IActionResult> CheckInReservation(int reservationId)
        => this.ToResponse(await _booking.CheckInReservationAsync(reservationId));

    [HttpPost("check-in/walk-in")]
    public async Task<IActionResult> CheckInWalkIn(WalkInRequest request)
        => this.ToResponse(await _booking.CheckInWalkInAsync(request.Plate, request.Type, request.SlotId));

    [HttpPost("check-out/{sessionId:int}")]
    public async Task<IActionResult> CheckOut(int sessionId)
    {
        var result = await _booking.CheckOutAsync(sessionId);
        if (!result.Ok) return BadRequest(new { error = result.Message });
        return Ok(new { message = result.Message, invoiceId = result.Value!.Id, total = result.Value.Total });
    }
}
