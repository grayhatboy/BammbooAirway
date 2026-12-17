namespace BamnbooAirways.Entities;

public enum UserRole { Customer, Admin }
public enum FareClass { Economy, PremiumEconomy, Business, First }
public enum BookingStatus { Blocked, Confirmed, Cancelled, Refunded }
public enum LoyaltyTransactionType { Earned, Redeemed, Adjustment, Reversed }

public sealed class AirlineUser
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Customer;
    public int SkyMiles { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<LoyaltyTransaction> LoyaltyTransactions { get; set; } = new List<LoyaltyTransaction>();
}

public sealed class Airport
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public ICollection<Flight> DepartingFlights { get; set; } = new List<Flight>();
    public ICollection<Flight> ArrivingFlights { get; set; } = new List<Flight>();
}

public sealed class Flight
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FlightNumber { get; set; } = string.Empty;
    public Guid OriginAirportId { get; set; }
    public Airport? OriginAirport { get; set; }
    public Guid DestinationAirportId { get; set; }
    public Airport? DestinationAirport { get; set; }
    public DateTime DepartureAtUtc { get; set; }
    public DateTime ArrivalAtUtc { get; set; }
    public ICollection<FlightFare> Fares { get; set; } = new List<FlightFare>();
    public ICollection<FlightSeat> Seats { get; set; } = new List<FlightSeat>();
}

public sealed class FlightFare
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid FlightId { get; set; }
    public Flight? Flight { get; set; }
    public FareClass Class { get; set; }
    public decimal Price { get; set; }
}

public sealed class FlightSeat
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid FlightId { get; set; }
    public Flight? Flight { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public FareClass Class { get; set; }
    public bool IsAvailable { get; set; } = true;
}

public sealed class Booking
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string BookingReference { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public AirlineUser? User { get; set; }
    public Guid FlightId { get; set; }
    public Flight? Flight { get; set; }
    public DateTime DepartureAtUtc { get; set; }
    public DateTime BookedAtUtc { get; set; } = DateTime.UtcNow;
    public BookingStatus Status { get; set; } = BookingStatus.Blocked;
    public decimal TotalAmount { get; set; }
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    public ICollection<FlightChange> FlightChanges { get; set; } = new List<FlightChange>();
    public ICollection<Refund> Refunds { get; set; } = new List<Refund>();
}

public sealed class Ticket
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string TicketNumber { get; set; } = string.Empty;
    public Guid BookingId { get; set; }
    public Booking? Booking { get; set; }
    public Guid FlightSeatId { get; set; }
    public FlightSeat? FlightSeat { get; set; }
    public decimal Price { get; set; }
}

public sealed class FlightChange
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BookingId { get; set; }
    public Booking? Booking { get; set; }
    public Guid OldFlightId { get; set; }
    public Guid NewFlightId { get; set; }
    public DateTime ChangedAtUtc { get; set; } = DateTime.UtcNow;
    public string? Reason { get; set; }
}

public sealed class Refund
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BookingId { get; set; }
    public Booking? Booking { get; set; }
    public decimal Amount { get; set; }
    public DateTime RefundedAtUtc { get; set; } = DateTime.UtcNow;
    public string? Reason { get; set; }
}

public sealed class LoyaltyTransaction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public AirlineUser? User { get; set; }
    public Guid? BookingId { get; set; }
    public LoyaltyTransactionType Type { get; set; }
    public int Points { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string? Description { get; set; }
}
