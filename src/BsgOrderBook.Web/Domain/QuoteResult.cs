namespace BsgOrderBook.Web.Domain;

public sealed record QuoteResult(
    decimal RequestedBtc,
    decimal FilledBtc,
    decimal TotalEur,
    decimal AveragePriceEur,
    decimal? WorstPriceEur,
    bool IsFullyFilled,
    DateTimeOffset SnapshotAcquiredAtUtc,
    IReadOnlyList<QuoteFill> Fills);
