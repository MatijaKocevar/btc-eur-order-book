namespace BsgOrderBook.Web.Domain;

public sealed record OrderBookSnapshot(
    DateTimeOffset AcquiredAtUtc,
    long ExchangeTimestamp,
    IReadOnlyList<OrderBookLevel> Bids,
    IReadOnlyList<OrderBookLevel> Asks)
{
    public decimal? BestBid => Bids.Count > 0 ? Bids[0].Price : null;
    public decimal? BestAsk => Asks.Count > 0 ? Asks[0].Price : null;

    public decimal? Spread =>
        BestBid is { } bid && BestAsk is { } ask ? ask - bid : null;
}
