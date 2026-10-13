namespace SmartParking.Domain;

public class Vehicle
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public AppUser? User { get; set; }
    public string Plate { get; set; } = "";
    public VehicleType Type { get; set; }
    public string? Note { get; set; }
}

public class Reservation
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public AppUser User { get; set; } = null!;
    public int VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;
    public int ParkingSlotId { get; set; }
    public ParkingSlot ParkingSlot { get; set; } = null!;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public class ParkingSession
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;
    public int ParkingSlotId { get; set; }
    public ParkingSlot ParkingSlot { get; set; } = null!;
    public int? ReservationId { get; set; }
    public Reservation? Reservation { get; set; }
    public DateTime CheckInTime { get; set; } = DateTime.Now;
    public DateTime? CheckOutTime { get; set; }
    public SessionStatus Status { get; set; } = SessionStatus.Active;
    public decimal Fee { get; set; }
    public List<Ticket> Tickets { get; set; } = new();
}

public class Ticket
{
    public int Id { get; set; }
    public int ParkingSessionId { get; set; }
    public ParkingSession ParkingSession { get; set; } = null!;
    public string Code { get; set; } = "";
    public TicketStatus Status { get; set; } = TicketStatus.Active;
    public DateTime IssuedAt { get; set; } = DateTime.Now;
}
