namespace SmartParking.Models;

public enum SlotStatus { Free, Occupied, Reserved, Maintenance }

public class ParkingSlot
{
    public string Code { get; set; } = "";
    public string Zone { get; set; } = "";
    public SlotStatus Status { get; set; }
    public string? Plate { get; set; }
    public DateTime? EntryTime { get; set; }
    public string Sensor { get; set; } = "";
}
