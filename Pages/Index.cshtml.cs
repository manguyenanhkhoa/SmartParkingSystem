using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartParking.Data;
using SmartParking.Models;

namespace SmartParking.Pages;

public class IndexModel : PageModel
{
    public int Total { get; private set; }
    public int Free { get; private set; }
    public int Occupied { get; private set; }
    public int Reserved { get; private set; }
    public int Maintenance { get; private set; }
    public int BookingsToday { get; private set; }
    public List<ActivityItem> Activities { get; private set; } = new();
    public List<Device> Devices { get; private set; } = new();

    public int Percent(int count) => Total == 0 ? 0 : (int)Math.Round(count * 100.0 / Total);

    public void OnGet()
    {
        var slots = SlotStore.All;
        Total = slots.Count;
        Free = slots.Count(s => s.Status == SlotStatus.Free);
        Occupied = slots.Count(s => s.Status == SlotStatus.Occupied);
        Reserved = slots.Count(s => s.Status == SlotStatus.Reserved);
        Maintenance = slots.Count(s => s.Status == SlotStatus.Maintenance);
        BookingsToday = BookingStore.All.Count;
        Activities = ActivityStore.Recent;
        Devices = DeviceStore.Devices;
    }
}
