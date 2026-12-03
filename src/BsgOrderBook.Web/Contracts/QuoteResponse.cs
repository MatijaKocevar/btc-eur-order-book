namespace BsgOrderBook.Web.Contracts;

public sealed record QuoteResponse(
    decimal RequestedBtc,
    decimal FilledBtc,
    decimal TotalEur,
    decimal AveragePriceEur,
    decimal? WorstPriceEur,
    bool IsFullyFilled,
    DateTimeOffset SnapshotAcquiredAtUtc,
    IReadOnlyList<QuoteFillResponse> Fills);
