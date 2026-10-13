using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Domain;

namespace SmartParking.Application.Services;

public record RevenuePoint(string Label, decimal Amount);

public record DashboardStats(
    int Total,
    int Free,
    int Occupied,
    int Reserved,
    int Maintenance,
    int ActiveSessions,
    int ReservationsToday,
    decimal RevenueToday,
    int UnpaidInvoices,
    int OpenSupport,
    List<RevenuePoint> Revenue7Days);

public class DashboardService
{
    private readonly IAppDbContext _db;

    public DashboardService(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<DashboardStats> GetAsync()
    {
        var slotCounts = await _db.ParkingSlots
            .GroupBy(s => s.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();
        int CountOf(SlotStatus status) => slotCounts.FirstOrDefault(x => x.Status == status)?.Count ?? 0;

        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var from = today.AddDays(-6);

        var paid = await _db.Payments
            .Where(p => p.Status == PaymentStatus.Paid && p.PaidAt != null && p.PaidAt >= from)
            .Select(p => new { p.PaidAt, p.Amount })
            .ToListAsync();

        var revenue = Enumerable.Range(0, 7)
            .Select(i => from.AddDays(i))
            .Select(d => new RevenuePoint(d.ToString("dd/MM"), paid.Where(p => p.PaidAt!.Value.Date == d).Sum(p => p.Amount)))
            .ToList();

        return new DashboardStats(
            slotCounts.Sum(x => x.Count),
            CountOf(SlotStatus.Free),
            CountOf(SlotStatus.Occupied),
            CountOf(SlotStatus.Reserved),
            CountOf(SlotStatus.Maintenance),
            await _db.ParkingSessions.CountAsync(s => s.Status == SessionStatus.Active),
            await _db.Reservations.CountAsync(r => r.CreatedAt >= today && r.CreatedAt < tomorrow),
            revenue.Last().Amount,
            await _db.Invoices.CountAsync(i => i.Status == InvoiceStatus.Unpaid),
            await _db.SupportTickets.CountAsync(t => t.Status != SupportStatus.Closed),
            revenue);
    }
}
