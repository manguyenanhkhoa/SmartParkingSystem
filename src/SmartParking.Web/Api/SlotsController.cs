using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartParking.Application.Services;
using SmartParking.Domain;
using SmartParking.Web.Extensions;

namespace SmartParking.Web.Api;

public record SensorRequest(string DeviceCode, string SlotCode, bool Occupied);
public record SlotStatusRequest(SlotStatus Status);

[ApiController]
[Route("api/slots")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class SlotsController : ControllerBase
{
    private readonly ParkingService _parking;

    public SlotsController(ParkingService parking)
    {
        _parking = parking;
    }

    [HttpGet]
    public async Task<IActionResult> GetMap()
    {
        var zones = await _parking.GetMapAsync();
        return Ok(zones.Select(z => new
        {
            z.Id,
            z.Name,
            Lot = z.ParkingLot.Name,
            Slots = z.Slots.Select(s => new { s.Id, s.Code, Type = s.Type.ToString(), Status = s.Status.ToString() })
        }));
    }

    [HttpPost("sensor")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Staff")]
    public async Task<IActionResult> Sensor(SensorRequest request)
        => this.ToResponse(await _parking.ReportSensorAsync(request.DeviceCode, request.SlotCode, request.Occupied));

    [HttpPatch("{id:int}/status")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Staff")]
    public async Task<IActionResult> SetStatus(int id, SlotStatusRequest request)
        => this.ToResponse(await _parking.SetSlotStatusAsync(id, request.Status));
}
