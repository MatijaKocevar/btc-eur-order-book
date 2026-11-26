namespace BsgOrderBook.Web.Data;

public sealed record SnapshotSummary(
    long Id,
    DateTimeOffset AcquiredAtUtc,
    long ExchangeTimestamp,
    int BidCount,
    int AskCount,
    decimal? BestBid,
    decimal? BestAsk);
