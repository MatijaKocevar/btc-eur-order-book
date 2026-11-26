using BsgOrderBook.Web.Data;

namespace BsgOrderBook.Web.Api.Contracts;

public sealed record SnapshotSummaryResponse(
    long Id,
    DateTimeOffset AcquiredAtUtc,
    long ExchangeTimestamp,
    int BidCount,
    int AskCount,
    decimal? BestBid,
    decimal? BestAsk)
{
    public static SnapshotSummaryResponse FromSummary(SnapshotSummary summary) => new(
        summary.Id,
        summary.AcquiredAtUtc,
        summary.ExchangeTimestamp,
        summary.BidCount,
        summary.AskCount,
        summary.BestBid,
        summary.BestAsk);
}
