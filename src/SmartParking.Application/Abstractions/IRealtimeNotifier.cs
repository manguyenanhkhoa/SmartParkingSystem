namespace SmartParking.Application.Abstractions;

public interface IRealtimeNotifier
{
    Task SlotChangedAsync(string slotCode, string status);
}
