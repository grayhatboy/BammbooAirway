namespace BamnbooAirways.Helpers;

public static class DateCalculationHelper
{
    public static int DaysUntilDeparture(DateTime departureAtUtc, DateTime? nowUtc = null)
    {
        EnsureUtc(departureAtUtc, nameof(departureAtUtc));
        var current = nowUtc ?? DateTime.UtcNow;
        EnsureUtc(current, nameof(nowUtc));
        return DateOnly.FromDateTime(departureAtUtc).DayNumber - DateOnly.FromDateTime(current).DayNumber;
    }

    public static bool HasDeparturePassed(DateTime departureAtUtc, DateTime? nowUtc = null)
    {
        EnsureUtc(departureAtUtc, nameof(departureAtUtc));
        var current = nowUtc ?? DateTime.UtcNow;
        EnsureUtc(current, nameof(nowUtc));
        return departureAtUtc <= current;
    }

    private static void EnsureUtc(DateTime value, string parameterName)
    {
        if (value.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Date/time value must be UTC.", parameterName);
    }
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
