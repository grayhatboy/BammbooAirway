using BamnbooAirways.DTOs;
using BamnbooAirways.Entities;
using BamnbooAirways.Helpers;
using BamnbooAirways.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BamnbooAirways.Controllers;

[ApiController]
[Route("api/airports")]
public sealed class AirportsController(IEntityService<Airport> airports) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<AirportResponse>>> GetAll(CancellationToken cancellationToken) =>
        Ok((await airports.ListAsync(cancellationToken)).Select(ToResponse).ToArray());

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<AirportResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var airport = await airports.GetByIdAsync(id, cancellationToken);
        return airport is null ? NotFound() : Ok(ToResponse(airport));
    }

    [HttpPost]
    [Authorize(Roles = RoleConstants.Admin)]
    public async Task<ActionResult<AirportResponse>> Create(CreateAirportRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Code) || request.Code.Trim().Length != 3 ||
            string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.City) || string.IsNullOrWhiteSpace(request.Country))
            return BadRequest("Mã sân bay phải có 3 ký tự; tên, thành phố và quốc gia là bắt buộc.");

        var airport = new Airport
        {
            Code = request.Code.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            City = request.City.Trim(),
            Country = request.Country.Trim()
        };
        await airports.AddAsync(airport, cancellationToken);
        await airports.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = airport.Id }, ToResponse(airport));
    }

    private static AirportResponse ToResponse(Airport airport) =>
        new(airport.Id, airport.Code, airport.Name, airport.City, airport.Country);
}
