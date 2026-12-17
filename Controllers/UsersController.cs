using BamnbooAirways.DTOs;
using BamnbooAirways.Entities;
using BamnbooAirways.Helpers;
using BamnbooAirways.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BamnbooAirways.Controllers;

[ApiController]
[Authorize]
[Route("api/users")]
public sealed class UsersController(IEntityService<AirlineUser> users) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = RoleConstants.Admin)]
    public async Task<ActionResult<IReadOnlyList<UserResponse>>> GetAll(CancellationToken cancellationToken) =>
        Ok((await users.ListAsync(cancellationToken)).Select(ToResponse).ToArray());

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        if (!User.IsInRole(RoleConstants.Admin))
        {
            if (!Guid.TryParse(User.FindFirst("UserId")?.Value, out var currentUserId) || currentUserId != id)
                return Forbid();
        }

        var user = await users.GetByIdAsync(id, cancellationToken);
        return user is null ? NotFound() : Ok(ToResponse(user));
    }

    private static UserResponse ToResponse(AirlineUser user) =>
        new(user.Id, user.FullName, user.Email, user.Role, user.SkyMiles);
}
