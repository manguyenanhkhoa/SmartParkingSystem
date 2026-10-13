namespace SmartParking.Models;

public enum DeviceStatus { Online, Maintenance }

public class Device
{
    public string Code { get; set; } = "";
    public string Description { get; set; } = "";
    public string Location { get; set; } = "";
    public DeviceStatus Status { get; set; }
}

public class Notification
{
    public string Title { get; set; } = "";
    public string Detail { get; set; } = "";
    public string Time { get; set; } = "";
    public string Tone { get; set; } = "";
}
