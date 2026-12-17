using BamnbooAirways.Entities;

namespace BamnbooAirways.Helpers;

public static class BookingStatusConstants
{
    public const string Blocked = "BLOCKED";
    public const string Confirmed = "CONFIRMED";
    public const string Cancelled = "CANCELLED";
    public const string Refunded = "REFUNDED";

    public static string ToValue(BookingStatus status) => status switch
    {
        BookingStatus.Blocked => Blocked,
        BookingStatus.Confirmed => Confirmed,
        BookingStatus.Cancelled => Cancelled,
        BookingStatus.Refunded => Refunded,
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown booking status.")
    };
}

public static class TicketStatusConstants
{
    public const string Blocked = "BLOCKED";
    public const string Confirmed = "CONFIRMED";
    public const string Cancelled = "CANCELLED";

    public static string FromBookingStatus(BookingStatus status) => status switch
    {
        BookingStatus.Blocked => Blocked,
        BookingStatus.Confirmed => Confirmed,
        BookingStatus.Cancelled or BookingStatus.Refunded => Cancelled,
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown booking status.")
    };
}

public static class RoleConstants
{
    public const string Customer = "Customer";
    public const string Admin = "Admin";
}
