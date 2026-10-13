namespace SmartParking.Application.Common;

public static class PricingCalculator
{
    public static decimal Calculate(decimal pricePerHour, decimal maxPerDay, DateTime checkIn, DateTime checkOut)
    {
        var minutes = Math.Max(0, (checkOut - checkIn).TotalMinutes);
        var hours = Math.Max(1, (int)Math.Ceiling(minutes / 60.0));

        if (maxPerDay <= 0) return hours * pricePerHour;

        var days = hours / 24;
        var rest = hours % 24;
        return days * maxPerDay + Math.Min(rest * pricePerHour, maxPerDay);
    }

    public static decimal DiscountAmount(decimal subtotal, int percent)
    {
        var safePercent = Math.Clamp(percent, 0, 100);
        return Math.Round(subtotal * safePercent / 100m, 0);
    }
}
