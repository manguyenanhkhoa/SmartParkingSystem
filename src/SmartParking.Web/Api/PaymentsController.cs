using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Services;
using SmartParking.Web.Extensions;

namespace SmartParking.Web.Api;

public record PayRequest(int InvoiceId, int MethodId, string? PromoCode);

[ApiController]
[Route("api/payments")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class PaymentsController : ControllerBase
{
    private readonly IAppDbContext _db;
    private readonly PaymentService _payments;

    public PaymentsController(IAppDbContext db, PaymentService payments)
    {
        _db = db;
        _payments = payments;
    }

    [HttpGet("methods")]
    public async Task<IActionResult> Methods()
        => Ok(await _db.PaymentMethods.Where(m => m.IsActive).Select(m => new { m.Id, m.Code, m.Name }).ToListAsync());

    [HttpGet("invoices")]
    public async Task<IActionResult> Invoices()
    {
        var userId = User.GetUserId()!.Value;
        var items = await _db.Invoices
            .Where(i => i.UserId == userId)
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => new
            {
                i.Id,
                Plate = i.ParkingSession.Vehicle.Plate,
                i.Subtotal,
                i.Discount,
                i.Total,
                Status = i.Status.ToString(),
                i.CreatedAt
            })
            .ToListAsync();
        return Ok(items);
    }

    [HttpPost("pay")]
    public async Task<IActionResult> Pay(PayRequest request)
        => this.ToResponse(await _payments.PayInvoiceAsync(request.InvoiceId, request.MethodId, request.PromoCode, User.GetUserId()!.Value, User.IsStaff()));
}
