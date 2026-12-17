using BamnbooAirways.Entities;

namespace BamnbooAirways.Services;

public interface ILoyaltyService
{
    Task<IReadOnlyList<LoyaltyTransaction>> GetHistoryAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<LoyaltyTransaction?> AdjustPointsAsync(Guid userId, int points, string? description, CancellationToken cancellationToken = default);
}
