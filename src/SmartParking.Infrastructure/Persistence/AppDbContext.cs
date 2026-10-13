using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Abstractions;
using SmartParking.Domain;

namespace SmartParking.Infrastructure.Persistence;

public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AppUser> Users { get; set; } = null!;
    public DbSet<Role> Roles { get; set; } = null!;
    public DbSet<UserRole> UserRoles { get; set; } = null!;
    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
    public DbSet<AuditLog> AuditLogs { get; set; } = null!;
    public DbSet<SystemSetting> SystemSettings { get; set; } = null!;
    public DbSet<ParkingLot> ParkingLots { get; set; } = null!;
    public DbSet<ParkingZone> ParkingZones { get; set; } = null!;
    public DbSet<ParkingSlot> ParkingSlots { get; set; } = null!;
    public DbSet<Device> Devices { get; set; } = null!;
    public DbSet<SensorLog> SensorLogs { get; set; } = null!;
    public DbSet<Vehicle> Vehicles { get; set; } = null!;
    public DbSet<Reservation> Reservations { get; set; } = null!;
    public DbSet<ParkingSession> ParkingSessions { get; set; } = null!;
    public DbSet<Ticket> Tickets { get; set; } = null!;
    public DbSet<PricingRule> PricingRules { get; set; } = null!;
    public DbSet<Promotion> Promotions { get; set; } = null!;
    public DbSet<PaymentMethod> PaymentMethods { get; set; } = null!;
    public DbSet<Payment> Payments { get; set; } = null!;
    public DbSet<Invoice> Invoices { get; set; } = null!;
    public DbSet<Wallet> Wallets { get; set; } = null!;
    public DbSet<WalletTransaction> WalletTransactions { get; set; } = null!;
    public DbSet<Notification> Notifications { get; set; } = null!;
    public DbSet<Review> Reviews { get; set; } = null!;
    public DbSet<SupportTicket> SupportTickets { get; set; } = null!;
    public DbSet<Employee> Employees { get; set; } = null!;
    public DbSet<Shift> Shifts { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<AppUser>().HasIndex(u => u.Email).IsUnique();
        builder.Entity<AppUser>().HasOne(u => u.Wallet).WithOne(w => w.User).HasForeignKey<Wallet>(w => w.UserId);
        builder.Entity<Role>().HasIndex(r => r.Name).IsUnique();
        builder.Entity<UserRole>().HasIndex(ur => new { ur.UserId, ur.RoleId }).IsUnique();
        builder.Entity<RefreshToken>().HasIndex(r => r.Token);
        builder.Entity<SystemSetting>().HasIndex(s => s.Key).IsUnique();
        builder.Entity<ParkingSlot>().HasIndex(s => s.Code).IsUnique();
        builder.Entity<Device>().HasIndex(d => d.Code).IsUnique();
        builder.Entity<Vehicle>().HasIndex(v => v.Plate).IsUnique();
        builder.Entity<Ticket>().HasIndex(t => t.Code).IsUnique();
        builder.Entity<Promotion>().HasIndex(p => p.Code).IsUnique();
        builder.Entity<PaymentMethod>().HasIndex(p => p.Code).IsUnique();

        foreach (var property in builder.Model.GetEntityTypes()
                     .SelectMany(e => e.GetProperties())
                     .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
        {
            property.SetPrecision(18);
            property.SetScale(2);
        }

        foreach (var foreignKey in builder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}
