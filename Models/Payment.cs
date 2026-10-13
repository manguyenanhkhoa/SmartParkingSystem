namespace SmartParking.Models;

public enum PaymentStatus { Done, Pending }

public class Payment
{
    public string Id { get; set; } = "";
    public string BookingId { get; set; } = "";
    public string Method { get; set; } = "";
    public DateTime Time { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; }
}

public class RevenuePoint
{
    public string Label { get; set; } = "";
    public decimal Amount { get; set; }
}

public class PriceRule
{
    public string Name { get; set; } = "";
    public string Detail { get; set; } = "";
    public string Tag { get; set; } = "";
    public string Tone { get; set; } = "";
}
