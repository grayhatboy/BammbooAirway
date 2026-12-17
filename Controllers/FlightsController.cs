using BamnbooAirways.DTOs;
using BamnbooAirways.Entities;
using BamnbooAirways.Helpers;
using BamnbooAirways.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BamnbooAirways.Controllers;

[ApiController]
[Route("api/flights")]
public sealed class FlightsController(
    IEntityService<Flight> flights,
    IEntityService<Airport> airports,
    IEntityService<FlightFare> fares,
    IEntityService<FlightSeat> seats) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<FlightResponse>>> GetAll(CancellationToken cancellationToken) =>
        Ok((await flights.ListAsync(cancellationToken)).Select(ToResponse).ToArray());

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<FlightResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var flight = await flights.GetByIdAsync(id, cancellationToken);
        return flight is null ? NotFound() : Ok(ToResponse(flight));
    }

    [HttpPost]
    [Authorize(Roles = RoleConstants.Admin)]
    public async Task<ActionResult<FlightResponse>> Create(CreateFlightRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.FlightNumber) || request.OriginAirportId == request.DestinationAirportId ||
            request.DepartureAtUtc.Kind != DateTimeKind.Utc || request.ArrivalAtUtc.Kind != DateTimeKind.Utc ||
            request.ArrivalAtUtc <= request.DepartureAtUtc)
            return BadRequest("Thông tin chuyến bay không hợp lệ; thời gian phải là UTC và giờ đến sau giờ khởi hành.");
        if (await airports.GetByIdAsync(request.OriginAirportId, cancellationToken) is null ||
            await airports.GetByIdAsync(request.DestinationAirportId, cancellationToken) is null)
            return BadRequest("Sân bay đi hoặc đến không tồn tại.");

        var flight = new Flight
        {
            FlightNumber = request.FlightNumber.Trim(),
            OriginAirportId = request.OriginAirportId,
            DestinationAirportId = request.DestinationAirportId,
            DepartureAtUtc = request.DepartureAtUtc,
            ArrivalAtUtc = request.ArrivalAtUtc
        };
        await flights.AddAsync(flight, cancellationToken);
        await flights.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = flight.Id }, ToResponse(flight));
    }

    [HttpGet("{flightId:guid}/seats")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<FlightSeat>>> GetSeats(Guid flightId, CancellationToken cancellationToken)
    {
        if (await flights.GetByIdAsync(flightId, cancellationToken) is null)
            return NotFound();
        return Ok((await seats.ListAsync(cancellationToken)).Where(x => x.FlightId == flightId));
    }

    [HttpPost("{flightId:guid}/fares")]
    [Authorize(Roles = RoleConstants.Admin)]
    public async Task<ActionResult<FlightFare>> AddFare(Guid flightId, CreateFlightFareRequest request, CancellationToken cancellationToken)
    {
        if (request.Price <= 0)
            return BadRequest("Giá vé phải lớn hơn 0.");
        if (await flights.GetByIdAsync(flightId, cancellationToken) is null)
            return NotFound();

        var fare = new FlightFare { FlightId = flightId, Class = request.Class, Price = request.Price };
        await fares.AddAsync(fare, cancellationToken);
        await fares.SaveChangesAsync(cancellationToken);
        return Created($"/api/flights/{flightId}/fares/{fare.Id}", fare);
    }

    [HttpPost("{flightId:guid}/seats")]
    [Authorize(Roles = RoleConstants.Admin)]
    public async Task<ActionResult<FlightSeat>> AddSeat(Guid flightId, CreateFlightSeatRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.SeatNumber))
            return BadRequest("Số ghế là bắt buộc.");
        if (await flights.GetByIdAsync(flightId, cancellationToken) is null)
            return NotFound();

        var seat = new FlightSeat { FlightId = flightId, SeatNumber = request.SeatNumber.Trim().ToUpperInvariant(), Class = request.Class };
        await seats.AddAsync(seat, cancellationToken);
        await seats.SaveChangesAsync(cancellationToken);
        return Created($"/api/flights/{flightId}/seats/{seat.Id}", seat);
    }

    private static FlightResponse ToResponse(Flight flight) =>
        new(flight.Id, flight.FlightNumber, flight.OriginAirportId, flight.DestinationAirportId, flight.DepartureAtUtc, flight.ArrivalAtUtc);
}
