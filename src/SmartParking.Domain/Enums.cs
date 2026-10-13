namespace SmartParking.Domain;

public static class RoleNames
{
    public const string Admin = "Admin";
    public const string Staff = "Staff";
    public const string Customer = "Customer";
}

public enum VehicleType { Motorbike, Car }
public enum SlotStatus { Free, Occupied, Reserved, Maintenance }
public enum ReservationStatus { Pending, Confirmed, CheckedIn, Completed, Cancelled }
public enum SessionStatus { Active, Completed }
public enum TicketStatus { Active, Used, Lost }
public enum PaymentStatus { Pending, Paid, Failed, Refunded }
public enum InvoiceStatus { Unpaid, Paid }
public enum DeviceType { Sensor, Camera, Barrier }
public enum DeviceStatus { Online, Offline, Maintenance }
public enum WalletTransactionType { TopUp, Payment, Refund }
public enum SupportStatus { Open, InProgress, Closed }
