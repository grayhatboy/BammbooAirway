using BamnbooAirways.Data;
using BamnbooAirways.Entities;
using Microsoft.EntityFrameworkCore;

namespace BamnbooAirways.Services;

public sealed class LoyaltyService(VNAirportDbContext dbContext) : ILoyaltyService
{
    public async Task<IReadOnlyList<LoyaltyTransaction>> GetHistoryAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await dbContext.LoyaltyTransactions.AsNoTracking().Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAtUtc).ToListAsync(cancellationToken);

    public async Task<LoyaltyTransaction?> AdjustPointsAsync(Guid userId, int points, string? description, CancellationToken cancellationToken = default)
    {
        if (points == 0)
            throw new ArgumentOutOfRangeException(nameof(points), "Điểm điều chỉnh phải khác 0.");

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        var user = await dbContext.Users.SingleOrDefaultAsync(x => x.Id == userId, cancellationToken);
        if (user is null)
            return null;
        if (user.SkyMiles + points < 0)
            throw new InvalidOperationException("Số dư SkyMiles không đủ để trừ điểm.");

        user.SkyMiles += points;
        var entry = new LoyaltyTransaction
        {
            UserId = userId,
            Points = points,
            Type = points > 0 ? LoyaltyTransactionType.Adjustment : LoyaltyTransactionType.Redeemed,
            Description = description
        };
        await dbContext.LoyaltyTransactions.AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return entry;
    }
}
