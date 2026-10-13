using Microsoft.AspNetCore.SignalR;
using SmartParking.Application.Abstractions;
using SmartParking.Web.Hubs;

namespace SmartParking.Web.Services;

public class SignalRNotifier : IRealtimeNotifier
{
    private readonly IHubContext<ParkingHub> _hub;

    public SignalRNotifier(IHubContext<ParkingHub> hub)
    {
        _hub = hub;
    }

    public Task SlotChangedAsync(string slotCode, string status)
        => _hub.Clients.All.SendAsync("SlotChanged", slotCode, status);
}
