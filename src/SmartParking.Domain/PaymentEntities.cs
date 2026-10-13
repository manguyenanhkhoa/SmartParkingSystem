namespace SmartParking.Domain;

public class PricingRule
{
    public int Id { get; set; }
    public VehicleType VehicleType { get; set; }
    public decimal PricePerHour { get; set; }
    public decimal MaxPerDay { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Promotion
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Description { get; set; } = "";
    public int DiscountPercent { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public bool IsActive { get; set; } = true;
}

public class PaymentMethod
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public bool IsActive { get; set; } = true;
}

public class Invoice
{
    public int Id { get; set; }
    public int ParkingSessionId { get; set; }
    public ParkingSession ParkingSession { get; set; } = null!;
    public int? UserId { get; set; }
    public AppUser? User { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
    public int? PromotionId { get; set; }
    public Promotion? Promotion { get; set; }
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Unpaid;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public List<Payment> Payments { get; set; } = new();
}

public class Payment
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    public Invoice Invoice { get; set; } = null!;
    public int PaymentMethodId { get; set; }
    public PaymentMethod PaymentMethod { get; set; } = null!;
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string Reference { get; set; } = "";
    public DateTime? PaidAt { get; set; }
}

public class Wallet
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public AppUser User { get; set; } = null!;
    public decimal Balance { get; set; }
    public List<WalletTransaction> Transactions { get; set; } = new();
}

public class WalletTransaction
{
    public int Id { get; set; }
    public int WalletId { get; set; }
    public Wallet Wallet { get; set; } = null!;
    public WalletTransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public string Note { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
