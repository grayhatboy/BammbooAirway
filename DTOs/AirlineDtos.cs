using BamnbooAirways.Entities;

namespace BamnbooAirways.DTOs;

public sealed record RegisterRequest(string FullName, string Email, string Password);
public sealed record LoginRequest(string Email, string Password);
public sealed record AuthResponse(string AccessToken, string TokenType, DateTime ExpiresAtUtc, UserResponse User);
public sealed record UserResponse(Guid Id, string FullName, string Email, UserRole Role, int SkyMiles);
public sealed record CreateAirportRequest(string Code, string Name, string City, string Country);
public sealed record AirportResponse(Guid Id, string Code, string Name, string City, string Country);
public sealed record CreateFlightRequest(string FlightNumber, Guid OriginAirportId, Guid DestinationAirportId, DateTime DepartureAtUtc, DateTime ArrivalAtUtc);
public sealed record FlightResponse(Guid Id, string FlightNumber, Guid OriginAirportId, Guid DestinationAirportId, DateTime DepartureAtUtc, DateTime ArrivalAtUtc);
public sealed record CreateFlightFareRequest(FareClass Class, decimal Price);
public sealed record CreateFlightSeatRequest(string SeatNumber, FareClass Class);
public sealed record CreateBookingRequest(Guid FlightId, IReadOnlyCollection<Guid> SeatIds);
public sealed record RescheduleBookingRequest(Guid NewFlightId, IReadOnlyCollection<Guid> SeatIds, string? Reason);
public sealed record CancelBookingRequest(string? Reason);
public sealed record BookingResponse(Guid Id, string BookingReference, Guid UserId, Guid FlightId, DateTime DepartureAtUtc, DateTime BookedAtUtc, string Status, decimal TotalAmount, IReadOnlyCollection<TicketResponse> Tickets);
public sealed record TicketResponse(Guid Id, string TicketNumber, Guid FlightSeatId, string SeatNumber, FareClass Class, string Status, decimal Price);
public sealed record LoyaltyTransactionResponse(Guid Id, Guid UserId, Guid? BookingId, LoyaltyTransactionType Type, int Points, DateTime CreatedAtUtc, string? Description);
