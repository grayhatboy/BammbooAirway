using System.Data;
using BamnbooAirways.Data;
using BamnbooAirways.Entities;
using BamnbooAirways.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BamnbooAirways.Services;

public sealed class BookingService(
    IBookingRepository bookingRepository,
    ILoyaltyService loyaltyService,
    VNAirportDbContext dbContext) : IBookingService
{
    public Task<IReadOnlyList<Booking>> ListAsync(CancellationToken cancellationToken = default) =>
        bookingRepository.ListAsync(cancellationToken);

    public Task<Booking?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        bookingRepository.GetByIdAsync(id, cancellationToken);

    public async Task<Booking> CreateBlockedAsync(Guid userId, Guid flightId, IReadOnlyCollection<Guid> seatIds, CancellationToken cancellationToken = default)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var booking = await bookingRepository.CreateBlockedAsync(userId, flightId, seatIds, cancellationToken);
        if (booking.Status == BookingStatus.Confirmed)
            await loyaltyService.AwardBookingPointsAsync(userId, booking.Id, booking.TotalAmount, cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return booking;
    }

    public async Task<Booking?> ConfirmAsync(Guid bookingId, CancellationToken cancellationToken = default)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var booking = await bookingRepository.ConfirmAsync(bookingId, cancellationToken);
        if (booking is null)
            return null;

        await loyaltyService.AwardBookingPointsAsync(booking.UserId, booking.Id, booking.TotalAmount, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return booking;
    }

    public Task<Booking?> RescheduleAsync(Guid bookingId, Guid newFlightId, IReadOnlyCollection<Guid> seatIds, string? reason, CancellationToken cancellationToken = default) =>
        bookingRepository.RescheduleAsync(bookingId, newFlightId, seatIds, reason, cancellationToken);

    public async Task<Booking?> CancelAsync(Guid bookingId, string? reason, CancellationToken cancellationToken = default)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var existingBooking = await bookingRepository.GetByIdAsync(bookingId, cancellationToken);
        if (existingBooking is null)
            return null;

        var wasConfirmed = existingBooking.Status == BookingStatus.Confirmed;
        var booking = await bookingRepository.CancelAsync(bookingId, reason, cancellationToken);
        if (booking is null)
            return null;

        if (wasConfirmed)
            await loyaltyService.RevokeBookingPointsAsync(booking.UserId, booking.Id, cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return booking;
    }
}
