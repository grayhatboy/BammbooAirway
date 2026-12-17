using System.Data;
using BamnbooAirways.Data;
using BamnbooAirways.Entities;
using BamnbooAirways.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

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

        await using var transaction = await BeginTransactionIfNeededAsync(cancellationToken);
        var user = await dbContext.Users.SingleOrDefaultAsync(x => x.Id == userId, cancellationToken);
        if (user is null)
            return null;

        user.SkyMiles = ApplyPointChange(user.SkyMiles, points);
        var entry = new LoyaltyTransaction
        {
            UserId = userId,
            Points = points,
            Type = points > 0 ? LoyaltyTransactionType.Adjustment : LoyaltyTransactionType.Redeemed,
            Description = description
        };
        await dbContext.LoyaltyTransactions.AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        await CommitIfOwnedAsync(transaction, cancellationToken);
        return entry;
    }

    public async Task<LoyaltyTransaction?> AwardBookingPointsAsync(Guid userId, Guid bookingId, decimal eligibleAmount, CancellationToken cancellationToken = default)
    {
        await using var transaction = await BeginTransactionIfNeededAsync(cancellationToken);
        var previousAward = await dbContext.LoyaltyTransactions.SingleOrDefaultAsync(
            x => x.BookingId == bookingId && x.Type == LoyaltyTransactionType.Earned,
            cancellationToken);
        if (previousAward is not null)
            return previousAward;

        var user = await dbContext.Users.SingleOrDefaultAsync(x => x.Id == userId, cancellationToken)
            ?? throw new InvalidOperationException("Không tìm thấy người dùng để cộng SkyMiles.");
        var points = LoyaltyPointsCalculationHelper.CalculateEarnedPoints(eligibleAmount);
        user.SkyMiles = ApplyPointChange(user.SkyMiles, points);

        var entry = new LoyaltyTransaction
        {
            UserId = userId,
            BookingId = bookingId,
            Type = LoyaltyTransactionType.Earned,
            Points = points,
            Description = "SkyMiles earned for confirmed booking."
        };
        await dbContext.LoyaltyTransactions.AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        await CommitIfOwnedAsync(transaction, cancellationToken);
        return entry;
    }

    public async Task<LoyaltyTransaction?> RevokeBookingPointsAsync(Guid userId, Guid bookingId, CancellationToken cancellationToken = default)
    {
        await using var transaction = await BeginTransactionIfNeededAsync(cancellationToken);
        var previousReversal = await dbContext.LoyaltyTransactions.SingleOrDefaultAsync(
            x => x.BookingId == bookingId && x.Type == LoyaltyTransactionType.Reversed,
            cancellationToken);
        if (previousReversal is not null)
            return previousReversal;

        var earnedPoints = await dbContext.LoyaltyTransactions
            .Where(x => x.BookingId == bookingId && x.Type == LoyaltyTransactionType.Earned)
            .Select(x => (long)x.Points)
            .SumAsync(cancellationToken);
        if (earnedPoints <= 0)
            return null;

        var user = await dbContext.Users.SingleOrDefaultAsync(x => x.Id == userId, cancellationToken)
            ?? throw new InvalidOperationException("Không tìm thấy người dùng để thu hồi SkyMiles.");
        var pointsToRevoke = (int)Math.Min(earnedPoints, user.SkyMiles);
        user.SkyMiles = ApplyPointChange(user.SkyMiles, -pointsToRevoke);

        var entry = new LoyaltyTransaction
        {
            UserId = userId,
            BookingId = bookingId,
            Type = LoyaltyTransactionType.Reversed,
            Points = -pointsToRevoke,
            Description = "SkyMiles reversed for cancelled booking."
        };
        await dbContext.LoyaltyTransactions.AddAsync(entry, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        await CommitIfOwnedAsync(transaction, cancellationToken);
        return entry;
    }

    private async Task<IDbContextTransaction?> BeginTransactionIfNeededAsync(CancellationToken cancellationToken) =>
        dbContext.Database.CurrentTransaction is null
            ? await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken)
            : null;

    private static async Task CommitIfOwnedAsync(IDbContextTransaction? transaction, CancellationToken cancellationToken)
    {
        if (transaction is not null)
            await transaction.CommitAsync(cancellationToken);
    }

    private static int ApplyPointChange(int currentBalance, int points)
    {
        var updatedBalance = (long)currentBalance + points;
        if (updatedBalance < 0)
            throw new InvalidOperationException("Số dư SkyMiles không đủ để trừ điểm.");
        if (updatedBalance > int.MaxValue)
            throw new InvalidOperationException("Số dư SkyMiles vượt quá giới hạn cho phép.");
        return (int)updatedBalance;
    }
}
