using SmartParking.Application.Common;
using Xunit;

namespace SmartParking.Tests;

public class PricingCalculatorTests
{
    private static readonly DateTime Start = new(2026, 10, 13, 8, 0, 0);

    [Theory]
    [InlineData(10, 25000)]
    [InlineData(60, 25000)]
    [InlineData(61, 50000)]
    [InlineData(180, 75000)]
    [InlineData(600, 150000)]
    [InlineData(1440, 150000)]
    [InlineData(1500, 175000)]
    public void Calculate_rounds_up_hours_and_caps_per_day(int minutes, int expected)
    {
        var fee = PricingCalculator.Calculate(25_000m, 150_000m, Start, Start.AddMinutes(minutes));
        Assert.Equal((decimal)expected, fee);
    }

    [Fact]
    public void Calculate_without_daily_cap_is_linear()
    {
        var fee = PricingCalculator.Calculate(5_000m, 0m, Start, Start.AddHours(30));
        Assert.Equal(150_000m, fee);
    }

    [Fact]
    public void Calculate_charges_at_least_one_hour()
    {
        var fee = PricingCalculator.Calculate(5_000m, 30_000m, Start, Start);
        Assert.Equal(5_000m, fee);
    }

    [Theory]
    [InlineData(100000, 10, 10000)]
    [InlineData(75000, 15, 11250)]
    [InlineData(50000, 0, 0)]
    [InlineData(50000, 150, 50000)]
    public void DiscountAmount_uses_percent_and_clamps(int subtotal, int percent, int expected)
    {
        Assert.Equal((decimal)expected, PricingCalculator.DiscountAmount(subtotal, percent));
    }
}
