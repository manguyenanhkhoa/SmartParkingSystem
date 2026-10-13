using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Application.Services;
using SmartParking.Domain;

namespace SmartParking.Web.Pages;

public class IndexModel : AppPageModel
{
    private readonly DashboardService _dashboard;
    private readonly IAppDbContext _db;

    public IndexModel(DashboardService dashboard, IAppDbContext db)
    {
        _dashboard = dashboard;
        _db = db;
    }

    public DashboardStats Stats { get; private set; } = null!;

    public List<ParkingSession> RecentSessions { get; private set; } = new();

    public int Percent(int count) => Stats.Total == 0 ? 0 : (int)Math.Round(count * 100.0 / Stats.Total);

    public int BarHeight(decimal amount)
    {
        var max = Stats.Revenue7Days.Max(r => r.Amount);
        return max == 0 ? 0 : (int)(amount * 100 / max);
    }

    public async Task OnGetAsync()
    {
        Stats = await _dashboard.GetAsync();
        RecentSessions = await _db.ParkingSessions
            .Include(s => s.Vehicle)
            .Include(s => s.ParkingSlot)
            .OrderByDescending(s => s.CheckInTime)
            .Take(6)
            .AsNoTracking()
            .ToListAsync();
    }
}
