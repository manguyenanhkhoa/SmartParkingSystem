namespace SmartParking.Models;

public enum BookingStatus { Pending, Confirmed, Parked, CheckedOut }

public class Booking
{
    public string Id { get; set; } = "";
    public string Plate { get; set; } = "";
    public string Customer { get; set; } = "";
    public string SlotCode { get; set; } = "";
    public DateTime Time { get; set; }
    public BookingStatus Status { get; set; }
}
