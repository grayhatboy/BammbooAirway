using BamnbooAirways.DTOs;
using BamnbooAirways.Entities;
using BamnbooAirways.Helpers;
using BamnbooAirways.Repositories;
using BamnbooAirways.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BamnbooAirways.Controllers;

[ApiController]
[Authorize]
[Route("api/bookings")]
public sealed class BookingsController(IBookingService bookings) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = RoleConstants.Admin)]
    public async Task<ActionResult<IReadOnlyList<BookingResponse>>> GetAll(CancellationToken cancellationToken) =>
        Ok((await bookings.ListAsync(cancellationToken)).Select(ToResponse).ToArray());

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BookingResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var booking = await bookings.GetByIdAsync(id, cancellationToken);
        if (booking is null)
            return NotFound();
        return IsOwnerOrAdmin(booking) ? Ok(ToResponse(booking)) : Forbid();
    }

    [HttpPost]
    public async Task<ActionResult<BookingResponse>> CreateBlocked(CreateBookingRequest request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("UserId")?.Value, out var userId))
            return Forbid();

        try
        {
            var booking = await bookings.CreateBlockedAsync(userId, request.FlightId, request.SeatIds, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = booking.Id }, ToResponse(booking));
        }
        catch (BookingRuleException exception)
        {
            return Conflict(exception.Message);
        }
    }

    [HttpPost("{id:guid}/confirm")]
    [Authorize(Roles = RoleConstants.Admin)]
    public async Task<ActionResult<BookingResponse>> Confirm(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var booking = await bookings.ConfirmAsync(id, cancellationToken);
            return booking is null ? NotFound() : Ok(ToResponse(booking));
        }
        catch (BookingRuleException exception)
        {
            return Conflict(exception.Message);
        }
    }

    [HttpPost("{id:guid}/reschedule")]
    public async Task<ActionResult<BookingResponse>> Reschedule(Guid id, RescheduleBookingRequest request, CancellationToken cancellationToken)
    {
        var existingBooking = await bookings.GetByIdAsync(id, cancellationToken);
        if (existingBooking is null)
            return NotFound();
        if (!IsOwnerOrAdmin(existingBooking))
            return Forbid();

        try
        {
            var booking = await bookings.RescheduleAsync(id, request.NewFlightId, request.SeatIds, request.Reason, cancellationToken);
            return booking is null ? NotFound() : Ok(ToResponse(booking));
        }
        catch (BookingRuleException exception)
        {
            return Conflict(exception.Message);
        }
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<BookingResponse>> Cancel(Guid id, CancelBookingRequest request, CancellationToken cancellationToken)
    {
        var existingBooking = await bookings.GetByIdAsync(id, cancellationToken);
        if (existingBooking is null)
            return NotFound();
        if (!IsOwnerOrAdmin(existingBooking))
            return Forbid();

        try
        {
            var booking = await bookings.CancelAsync(id, request.Reason, cancellationToken);
            return booking is null ? NotFound() : Ok(ToResponse(booking));
        }
        catch (BookingRuleException exception)
        {
            return Conflict(exception.Message);
        }
    }

    private bool IsOwnerOrAdmin(Booking booking) =>
        User.IsInRole(RoleConstants.Admin) ||
        (Guid.TryParse(User.FindFirst("UserId")?.Value, out var userId) && booking.UserId == userId);

    private static BookingResponse ToResponse(Booking booking) => new(
        booking.Id,
        booking.BookingReference,
        booking.UserId,
        booking.FlightId,
        booking.DepartureAtUtc,
        booking.BookedAtUtc,
        BookingStatusConstants.ToValue(booking.Status),
        booking.TotalAmount,
        booking.Tickets.Select(ticket => new TicketResponse(
            ticket.Id,
            ticket.TicketNumber,
            ticket.FlightSeatId,
            ticket.FlightSeat?.SeatNumber ?? string.Empty,
            ticket.FlightSeat?.Class ?? default,
            TicketStatusConstants.FromBookingStatus(booking.Status),
            ticket.Price)).ToArray());
}
