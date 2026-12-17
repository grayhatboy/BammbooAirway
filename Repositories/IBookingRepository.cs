using BamnbooAirways.Entities;

namespace BamnbooAirways.Repositories;

public interface IBookingRepository
{
    Task<IReadOnlyList<Booking>> ListAsync(CancellationToken cancellationToken = default);
    Task<Booking?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Booking> CreateBlockedAsync(Guid userId, Guid flightId, IReadOnlyCollection<Guid> seatIds, CancellationToken cancellationToken = default);
    Task<Booking?> ConfirmAsync(Guid bookingId, CancellationToken cancellationToken = default);
    Task<Booking?> RescheduleAsync(Guid bookingId, Guid newFlightId, IReadOnlyCollection<Guid> seatIds, string? reason, CancellationToken cancellationToken = default);
    Task<Booking?> CancelAsync(Guid bookingId, string? reason, CancellationToken cancellationToken = default);
}

public sealed class BookingRuleException(string message) : Exception(message);
