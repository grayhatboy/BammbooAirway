using System.Data;
using BamnbooAirways.Data;
using BamnbooAirways.Entities;
using BamnbooAirways.Helpers;
using Microsoft.EntityFrameworkCore;

namespace BamnbooAirways.Repositories;

public sealed class BookingRepository(VNAirportDbContext dbContext) : IBookingRepository
{
    public async Task<IReadOnlyList<Booking>> ListAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Bookings.AsNoTracking().Include(x => x.Tickets).ThenInclude(x => x.FlightSeat)
            .OrderByDescending(x => x.BookedAtUtc).ToListAsync(cancellationToken);

    public Task<Booking?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        LoadBooking(id, cancellationToken);

    public async Task<Booking> CreateBlockedAsync(Guid userId, Guid flightId, IReadOnlyCollection<Guid> seatIds, CancellationToken cancellationToken = default)
    {
        ValidateSeatSelection(seatIds);
        await using var transaction = await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        var userExists = await dbContext.Users.AnyAsync(x => x.Id == userId, cancellationToken);
        var flight = await dbContext.Flights.SingleOrDefaultAsync(x => x.Id == flightId, cancellationToken);
        if (!userExists || flight is null)
            throw new BookingRuleException("Người dùng hoặc chuyến bay không tồn tại.");

        var seats = await dbContext.FlightSeats.Where(x => seatIds.Contains(x.Id) && x.FlightId == flightId)
            .ToListAsync(cancellationToken);
        if (seats.Count != seatIds.Count || seats.Any(x => !x.IsAvailable))
            throw new BookingRuleException("Một hoặc nhiều ghế không tồn tại hoặc đã được đặt.");

        var fareClasses = seats.Select(x => x.Class).Distinct().ToArray();
        var fares = await dbContext.FlightFares.Where(x => x.FlightId == flightId && fareClasses.Contains(x.Class))
            .ToDictionaryAsync(x => x.Class, x => x.Price, cancellationToken);
        if (seats.Any(x => !fares.ContainsKey(x.Class)))
            throw new BookingRuleException("Chuyến bay chưa cấu hình giá cho một hoặc nhiều hạng ghế.");

        var booking = new Booking
        {
            BookingReference = $"VN{Guid.NewGuid():N}"[..12].ToUpperInvariant(),
            UserId = userId,
            FlightId = flightId,
            DepartureAtUtc = flight.DepartureAtUtc,
            Status = BookingStatus.Blocked,
            TotalAmount = seats.Sum(x => fares[x.Class]),
            Tickets = seats.Select(seat => new Ticket
            {
                TicketNumber = $"{Guid.NewGuid():N}"[..16].ToUpperInvariant(),
                FlightSeatId = seat.Id,
                Price = fares[seat.Class]
            }).ToList()
        };
        foreach (var seat in seats)
            seat.IsAvailable = false;

        await dbContext.Bookings.AddAsync(booking, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return (await LoadBooking(booking.Id, cancellationToken))!;
    }

    public async Task<Booking?> ConfirmAsync(Guid bookingId, CancellationToken cancellationToken = default)
    {
        var booking = await LoadBooking(bookingId, cancellationToken);
        if (booking is null)
            return null;
        if (booking.Status != BookingStatus.Blocked)
            throw new BookingRuleException("Chỉ có thể xác nhận đặt chỗ đang ở trạng thái BLOCKED.");

        booking.Status = BookingStatus.Confirmed;
        await dbContext.SaveChangesAsync(cancellationToken);
        return booking;
    }

    public async Task<Booking?> RescheduleAsync(Guid bookingId, Guid newFlightId, IReadOnlyCollection<Guid> seatIds, string? reason, CancellationToken cancellationToken = default)
    {
        ValidateSeatSelection(seatIds);
        await using var transaction = await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var booking = await LoadBooking(bookingId, cancellationToken);
        if (booking is null)
            return null;
        if (booking.Status != BookingStatus.Confirmed)
            throw new BookingRuleException("Chỉ có thể đổi lịch đặt chỗ đã CONFIRMED.");

        var newFlight = await dbContext.Flights.SingleOrDefaultAsync(x => x.Id == newFlightId, cancellationToken)
            ?? throw new BookingRuleException("Chuyến bay mới không tồn tại.");
        var newSeats = await dbContext.FlightSeats.Where(x => seatIds.Contains(x.Id) && x.FlightId == newFlightId)
            .ToListAsync(cancellationToken);
        if (newSeats.Count != seatIds.Count || newSeats.Any(x => !x.IsAvailable))
            throw new BookingRuleException("Một hoặc nhiều ghế trên chuyến bay mới không tồn tại hoặc đã được đặt.");
        var fareClasses = newSeats.Select(x => x.Class).Distinct().ToArray();
        var fares = await dbContext.FlightFares.Where(x => x.FlightId == newFlightId && fareClasses.Contains(x.Class))
            .ToDictionaryAsync(x => x.Class, x => x.Price, cancellationToken);
        if (newSeats.Any(x => !fares.ContainsKey(x.Class)))
            throw new BookingRuleException("Chuyến bay mới chưa cấu hình giá cho một hoặc nhiều hạng ghế.");

        var oldFlightId = booking.FlightId;
        foreach (var ticket in booking.Tickets)
        {
            var oldSeat = await dbContext.FlightSeats.SingleAsync(x => x.Id == ticket.FlightSeatId, cancellationToken);
            oldSeat.IsAvailable = true;
        }
        foreach (var seat in newSeats)
            seat.IsAvailable = false;

        booking.FlightId = newFlightId;
        booking.DepartureAtUtc = newFlight.DepartureAtUtc;
        booking.TotalAmount = newSeats.Sum(x => fares[x.Class]);
        for (var index = 0; index < booking.Tickets.Count; index++)
        {
            booking.Tickets.ElementAt(index).FlightSeatId = newSeats[index].Id;
            booking.Tickets.ElementAt(index).Price = fares[newSeats[index].Class];
        }
        booking.FlightChanges.Add(new FlightChange { OldFlightId = oldFlightId, NewFlightId = newFlightId, Reason = reason });

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return booking;
    }

    public async Task<Booking?> CancelAsync(Guid bookingId, string? reason, CancellationToken cancellationToken = default)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var booking = await LoadBooking(bookingId, cancellationToken);
        if (booking is null)
            return null;
        if (booking.Status is not (BookingStatus.Blocked or BookingStatus.Confirmed))
            throw new BookingRuleException("Đặt chỗ này đã được hủy hoặc hoàn tiền trước đó.");

        foreach (var ticket in booking.Tickets)
        {
            var seat = await dbContext.FlightSeats.SingleAsync(x => x.Id == ticket.FlightSeatId, cancellationToken);
            seat.IsAvailable = true;
        }
        if (booking.Status == BookingStatus.Confirmed)
        {
            booking.Refunds.Add(new Refund
            {
                Amount = RefundCalculationHelper.CalculateRefund(booking.TotalAmount),
                Reason = reason
            });
            booking.Status = BookingStatus.Refunded;
        }
        else
        {
            booking.Status = BookingStatus.Cancelled;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return booking;
    }

    private Task<Booking?> LoadBooking(Guid id, CancellationToken cancellationToken) =>
        dbContext.Bookings.Include(x => x.Tickets).ThenInclude(x => x.FlightSeat)
            .Include(x => x.FlightChanges).Include(x => x.Refunds)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    private static void ValidateSeatSelection(IReadOnlyCollection<Guid> seatIds)
    {
        if (seatIds.Count == 0 || seatIds.Distinct().Count() != seatIds.Count)
            throw new BookingRuleException("Phải chọn ít nhất một ghế và không được chọn trùng.");
    }
}
