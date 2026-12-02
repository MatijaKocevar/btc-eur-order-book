namespace BsgOrderBook.Web.Contracts;

public sealed record OrderBookResponse(
    DateTimeOffset AcquiredAtUtc,
    long ExchangeTimestamp,
    decimal? BestBid,
    decimal? BestAsk,
    decimal? Spread,
    IReadOnlyList<OrderBookLevelResponse> Bids,
    IReadOnlyList<OrderBookLevelResponse> Asks);
