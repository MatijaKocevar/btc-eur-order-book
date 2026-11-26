using BsgOrderBook.Web.Domain;

using Microsoft.EntityFrameworkCore;

namespace BsgOrderBook.Web.Data;

public sealed class SnapshotAuditStore(IDbContextFactory<AuditDbContext> contextFactory)
    : ISnapshotAuditStore
{
    public async Task<long> RecordAsync(
        OrderBookSnapshot snapshot,
        string rawJson,
        CancellationToken cancellationToken)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);

        var entity = new OrderBookSnapshotEntity
        {
            AcquiredAtUtc = snapshot.AcquiredAtUtc.UtcDateTime,
            ExchangeTimestamp = snapshot.ExchangeTimestamp,
            PayloadJson = rawJson,
            BidCount = snapshot.Bids.Count,
            AskCount = snapshot.Asks.Count,
            BestBid = snapshot.BestBid,
            BestAsk = snapshot.BestAsk,
        };

        db.OrderBookSnapshots.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    public async Task<IReadOnlyList<SnapshotSummary>> GetRecentAsync(
        int limit,
        CancellationToken cancellationToken)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);

        return await db.OrderBookSnapshots
            .OrderByDescending(x => x.AcquiredAtUtc)
            .ThenByDescending(x => x.Id)
            .Take(limit)
            .Select(x => new SnapshotSummary(
                x.Id,
                new DateTimeOffset(x.AcquiredAtUtc, TimeSpan.Zero),
                x.ExchangeTimestamp,
                x.BidCount,
                x.AskCount,
                x.BestBid,
                x.BestAsk))
            .ToListAsync(cancellationToken);
    }
}
