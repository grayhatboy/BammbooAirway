using BamnbooAirways.Entities;
using BamnbooAirways.Repositories;

namespace BamnbooAirways.Services;

public sealed class BookingService(IBookingRepository bookingRepository) : IBookingService
{
    public Task<IReadOnlyList<Booking>> ListAsync(CancellationToken cancellationToken = default) =>
        bookingRepository.ListAsync(cancellationToken);

    public Task<Booking?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        bookingRepository.GetByIdAsync(id, cancellationToken);

    public Task<Booking> CreateBlockedAsync(Guid userId, Guid flightId, IReadOnlyCollection<Guid> seatIds, CancellationToken cancellationToken = default) =>
        bookingRepository.CreateBlockedAsync(userId, flightId, seatIds, cancellationToken);

    public Task<Booking?> ConfirmAsync(Guid bookingId, CancellationToken cancellationToken = default) =>
        bookingRepository.ConfirmAsync(bookingId, cancellationToken);

    public Task<Booking?> RescheduleAsync(Guid bookingId, Guid newFlightId, IReadOnlyCollection<Guid> seatIds, string? reason, CancellationToken cancellationToken = default) =>
        bookingRepository.RescheduleAsync(bookingId, newFlightId, seatIds, reason, cancellationToken);

    public Task<Booking?> CancelAsync(Guid bookingId, string? reason, CancellationToken cancellationToken = default) =>
        bookingRepository.CancelAsync(bookingId, reason, cancellationToken);
}
