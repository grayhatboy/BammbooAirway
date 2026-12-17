using BamnbooAirways.DTOs;
using BamnbooAirways.Services;
using BamnbooAirways.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BamnbooAirways.Controllers;

[ApiController]
[Authorize]
[Route("api/users/{userId:guid}/loyalty-transactions")]
public sealed class LoyaltyController(ILoyaltyService loyaltyService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<LoyaltyTransactionResponse>>> GetHistory(Guid userId, CancellationToken cancellationToken)
    {
        if (!User.IsInRole(nameof(UserRole.Admin)) &&
            (!Guid.TryParse(User.FindFirst("UserId")?.Value, out var currentUserId) || currentUserId != userId))
            return Forbid();

        var history = await loyaltyService.GetHistoryAsync(userId, cancellationToken);
        return Ok(history.Select(x => new LoyaltyTransactionResponse(x.Id, x.UserId, x.BookingId, x.Type, x.Points, x.CreatedAtUtc, x.Description)).ToArray());
    }
}
