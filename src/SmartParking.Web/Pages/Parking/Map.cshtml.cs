using SmartParking.Application.Services;
using SmartParking.Domain;

namespace SmartParking.Web.Pages.Parking;

public class MapModel : AppPageModel
{
    private readonly ParkingService _parking;

    public MapModel(ParkingService parking)
    {
        _parking = parking;
    }

    public List<ParkingZone> Zones { get; private set; } = new();

    public int CountOf(SlotStatus status) => Zones.SelectMany(z => z.Slots).Count(s => s.Status == status);

    public async Task OnGetAsync()
    {
        Zones = await _parking.GetMapAsync();
    }
}
