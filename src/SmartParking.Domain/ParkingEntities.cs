namespace SmartParking.Domain;

public class ParkingLot
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public List<ParkingZone> Zones { get; set; } = new();
}

public class ParkingZone
{
    public int Id { get; set; }
    public int ParkingLotId { get; set; }
    public ParkingLot ParkingLot { get; set; } = null!;
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public List<ParkingSlot> Slots { get; set; } = new();
}

public class ParkingSlot
{
    public int Id { get; set; }
    public int ParkingZoneId { get; set; }
    public ParkingZone ParkingZone { get; set; } = null!;
    public string Code { get; set; } = "";
    public VehicleType Type { get; set; } = VehicleType.Car;
    public SlotStatus Status { get; set; } = SlotStatus.Free;
}

public class Device
{
    public int Id { get; set; }
    public int? ParkingZoneId { get; set; }
    public ParkingZone? ParkingZone { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public DeviceType Type { get; set; }
    public DeviceStatus Status { get; set; } = DeviceStatus.Online;
    public DateTime? LastSeenAt { get; set; }
}

public class SensorLog
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public Device Device { get; set; } = null!;
    public int ParkingSlotId { get; set; }
    public ParkingSlot ParkingSlot { get; set; } = null!;
    public bool IsOccupied { get; set; }
    public DateTime RecordedAt { get; set; } = DateTime.Now;
}
