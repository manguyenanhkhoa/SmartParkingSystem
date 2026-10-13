using Microsoft.EntityFrameworkCore;
using SmartParking.Domain;

namespace SmartParking.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<AppUser> Users { get; }
    DbSet<Role> Roles { get; }
    DbSet<UserRole> UserRoles { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<AuditLog> AuditLogs { get; }
    DbSet<SystemSetting> SystemSettings { get; }
    DbSet<ParkingLot> ParkingLots { get; }
    DbSet<ParkingZone> ParkingZones { get; }
    DbSet<ParkingSlot> ParkingSlots { get; }
    DbSet<Device> Devices { get; }
    DbSet<SensorLog> SensorLogs { get; }
    DbSet<Vehicle> Vehicles { get; }
    DbSet<Reservation> Reservations { get; }
    DbSet<ParkingSession> ParkingSessions { get; }
    DbSet<Ticket> Tickets { get; }
    DbSet<PricingRule> PricingRules { get; }
    DbSet<Promotion> Promotions { get; }
    DbSet<PaymentMethod> PaymentMethods { get; }
    DbSet<Payment> Payments { get; }
    DbSet<Invoice> Invoices { get; }
    DbSet<Wallet> Wallets { get; }
    DbSet<WalletTransaction> WalletTransactions { get; }
    DbSet<Notification> Notifications { get; }
    DbSet<Review> Reviews { get; }
    DbSet<SupportTicket> SupportTickets { get; }
    DbSet<Employee> Employees { get; }
    DbSet<Shift> Shifts { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
