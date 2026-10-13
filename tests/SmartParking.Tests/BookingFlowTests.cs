using Microsoft.EntityFrameworkCore;
using SmartParking.Application.Services;
using SmartParking.Domain;
using SmartParking.Infrastructure.Persistence;
using Xunit;

namespace SmartParking.Tests;

public class BookingFlowTests
{
    private sealed class Setup
    {
        public AppDbContext Db { get; init; } = null!;
        public BookingService Booking { get; init; } = null!;
        public PaymentService Payments { get; init; } = null!;
        public AppUser User { get; init; } = null!;
        public Vehicle Car { get; init; } = null!;
        public ParkingSlot Slot { get; init; } = null!;
        public PaymentMethod Wallet { get; init; } = null!;
    }

    private static async Task<Setup> CreateAsync()
    {
        var db = TestDb.Create();

        var lot = new ParkingLot { Name = "Test", Address = "Test" };
        var zone = new ParkingZone { ParkingLot = lot, Name = "Zone" };
        var slot = new ParkingSlot { ParkingZone = zone, Code = "T01", Type = VehicleType.Car, Status = SlotStatus.Free };
        var user = new AppUser { FullName = "Tester", Email = "t@test.vn", PasswordHash = "x", Wallet = new Wallet { Balance = 50_000 } };
        var car = new Vehicle { User = user, Plate = "51H-123.45", Type = VehicleType.Car };
        var wallet = new PaymentMethod { Code = "WALLET", Name = "Ví" };

        db.AddRange(
            lot, zone, slot, user, car, wallet,
            new PricingRule { VehicleType = VehicleType.Car, PricePerHour = 25_000, MaxPerDay = 150_000 },
            new Promotion { Code = "TEST10", Description = "Test", DiscountPercent = 10, ValidFrom = DateTime.Today.AddDays(-1), ValidTo = DateTime.Today.AddDays(1) });
        await db.SaveChangesAsync();

        var notifications = new NotificationService(db);
        return new Setup
        {
            Db = db,
            Booking = new BookingService(db, new NullNotifier(), notifications),
            Payments = new PaymentService(db, notifications),
            User = user,
            Car = car,
            Slot = slot,
            Wallet = wallet
        };
    }

    private static async Task<Invoice> CheckedOutInvoiceAsync(Setup s)
    {
        var start = DateTime.Now.AddMinutes(10);
        var reserve = await s.Booking.CreateReservationAsync(s.User.Id, s.Car.Id, s.Slot.Id, start, start.AddHours(2));
        Assert.True(reserve.Ok, reserve.Message);

        var reservation = await s.Db.Reservations.SingleAsync();
        var checkIn = await s.Booking.CheckInReservationAsync(reservation.Id);
        Assert.True(checkIn.Ok, checkIn.Message);

        var session = await s.Db.ParkingSessions.SingleAsync();
        session.CheckInTime = DateTime.Now.AddMinutes(-170);
        await s.Db.SaveChangesAsync();

        var checkOut = await s.Booking.CheckOutAsync(session.Id);
        Assert.True(checkOut.Ok, checkOut.Message);
        return checkOut.Value!;
    }

    [Fact]
    public async Task Reservation_marks_slot_reserved()
    {
        var s = await CreateAsync();
        var start = DateTime.Now.AddMinutes(10);

        var result = await s.Booking.CreateReservationAsync(s.User.Id, s.Car.Id, s.Slot.Id, start, start.AddHours(2));

        Assert.True(result.Ok);
        Assert.Equal(SlotStatus.Reserved, s.Slot.Status);
    }

    [Fact]
    public async Task Second_reservation_on_same_slot_fails()
    {
        var s = await CreateAsync();
        var start = DateTime.Now.AddMinutes(10);
        await s.Booking.CreateReservationAsync(s.User.Id, s.Car.Id, s.Slot.Id, start, start.AddHours(2));

        var second = await s.Booking.CreateReservationAsync(s.User.Id, s.Car.Id, s.Slot.Id, start, start.AddHours(1));

        Assert.False(second.Ok);
    }

    [Fact]
    public async Task Reservation_fails_when_vehicle_type_does_not_match_slot()
    {
        var s = await CreateAsync();
        var bike = new Vehicle { UserId = s.User.Id, Plate = "59X1-678.90", Type = VehicleType.Motorbike };
        s.Db.Vehicles.Add(bike);
        await s.Db.SaveChangesAsync();
        var start = DateTime.Now.AddMinutes(10);

        var result = await s.Booking.CreateReservationAsync(s.User.Id, bike.Id, s.Slot.Id, start, start.AddHours(1));

        Assert.False(result.Ok);
    }

    [Fact]
    public async Task Cancel_reservation_frees_the_slot()
    {
        var s = await CreateAsync();
        var start = DateTime.Now.AddMinutes(10);
        await s.Booking.CreateReservationAsync(s.User.Id, s.Car.Id, s.Slot.Id, start, start.AddHours(2));
        var reservation = await s.Db.Reservations.SingleAsync();

        var cancel = await s.Booking.CancelReservationAsync(reservation.Id, s.User.Id, false);

        Assert.True(cancel.Ok);
        Assert.Equal(SlotStatus.Free, s.Slot.Status);
    }

    [Fact]
    public async Task Checkout_creates_unpaid_invoice_and_frees_slot()
    {
        var s = await CreateAsync();

        var invoice = await CheckedOutInvoiceAsync(s);

        Assert.Equal(75_000m, invoice.Total);
        Assert.Equal(InvoiceStatus.Unpaid, invoice.Status);
        Assert.Equal(SlotStatus.Free, s.Slot.Status);
    }

    [Fact]
    public async Task Wallet_payment_fails_when_balance_is_too_low_then_succeeds_after_top_up()
    {
        var s = await CreateAsync();
        var invoice = await CheckedOutInvoiceAsync(s);

        var tooLow = await s.Payments.PayInvoiceAsync(invoice.Id, s.Wallet.Id, null, s.User.Id, false);
        await s.Payments.TopUpAsync(s.User.Id, 100_000);
        var paid = await s.Payments.PayInvoiceAsync(invoice.Id, s.Wallet.Id, null, s.User.Id, false);

        Assert.False(tooLow.Ok);
        Assert.True(paid.Ok, paid.Message);
        Assert.Equal(InvoiceStatus.Paid, invoice.Status);
        Assert.Equal(75_000m, (await s.Payments.GetOrCreateWalletAsync(s.User.Id)).Balance);
    }

    [Fact]
    public async Task Promotion_reduces_invoice_total()
    {
        var s = await CreateAsync();
        var invoice = await CheckedOutInvoiceAsync(s);
        await s.Payments.TopUpAsync(s.User.Id, 100_000);

        var paid = await s.Payments.PayInvoiceAsync(invoice.Id, s.Wallet.Id, "test10", s.User.Id, false);

        Assert.True(paid.Ok, paid.Message);
        Assert.Equal(7_500m, invoice.Discount);
        Assert.Equal(67_500m, invoice.Total);
    }

    [Fact]
    public async Task Another_user_cannot_pay_someone_elses_invoice()
    {
        var s = await CreateAsync();
        var invoice = await CheckedOutInvoiceAsync(s);

        var result = await s.Payments.PayInvoiceAsync(invoice.Id, s.Wallet.Id, null, s.User.Id + 999, false);

        Assert.False(result.Ok);
    }
}
