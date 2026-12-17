namespace BamnbooAirways.Helpers;

public static class DateCalculationHelper
{
    public const decimal MinimumDaysForBlockedBooking = 14m;

    public static decimal DaysUntilDeparture(DateTime departureAtUtc, DateTime? nowUtc = null)
    {
        var departure = NormalizeUtc(departureAtUtc);
        var current = NormalizeUtc(nowUtc ?? DateTime.UtcNow);
        return (decimal)(departure.Ticks - current.Ticks) / TimeSpan.TicksPerDay;
    }

    public static bool CanBeBlocked(DateTime departureAtUtc, DateTime? nowUtc = null) =>
        DaysUntilDeparture(departureAtUtc, nowUtc) >= MinimumDaysForBlockedBooking;

    public static decimal GetRefundPercentage(DateTime departureAtUtc, DateTime? nowUtc = null)
    {
        var daysUntilDeparture = DaysUntilDeparture(departureAtUtc, nowUtc);
        return daysUntilDeparture switch
        {
            >= 14m => 100m,
            >= 2m => 50m,
            _ => 0m
        };
    }

    public static bool HasDeparturePassed(DateTime departureAtUtc, DateTime? nowUtc = null) =>
        DaysUntilDeparture(departureAtUtc, nowUtc) <= 0m;

    private static DateTime NormalizeUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };
}

public static class RefundCalculationHelper
{
    public static decimal CalculateRefund(decimal paidAmount, decimal refundPercentage = 100m)
    {
        if (paidAmount < 0)
            throw new ArgumentOutOfRangeException(nameof(paidAmount), "Paid amount cannot be negative.");
        if (refundPercentage is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(refundPercentage), "Refund percentage must be between 0 and 100.");

        return decimal.Round(paidAmount * refundPercentage / 100m, 2, MidpointRounding.ToEven);
    }
}

public static class LoyaltyPointsCalculationHelper
{
    public static int CalculateEarnedPoints(decimal eligibleAmount, decimal currencyPerPoint = 10000m)
    {
        if (eligibleAmount < 0)
            throw new ArgumentOutOfRangeException(nameof(eligibleAmount), "Eligible amount cannot be negative.");
        if (currencyPerPoint <= 0)
            throw new ArgumentOutOfRangeException(nameof(currencyPerPoint), "Currency per point must be greater than zero.");

        var points = decimal.Floor(eligibleAmount / currencyPerPoint);
        if (points > int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(eligibleAmount), "Calculated points exceed the supported range.");

        return (int)points;
    }
}
