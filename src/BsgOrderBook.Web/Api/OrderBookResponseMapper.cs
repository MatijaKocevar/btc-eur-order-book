using BsgOrderBook.Web.Api.Contracts;
using BsgOrderBook.Web.Domain;

namespace BsgOrderBook.Web.Api;

public static class OrderBookResponseMapper
{
    public static OrderBookResponse FromSnapshot(OrderBookSnapshot snapshot) => new(
        snapshot.AcquiredAtUtc,
        snapshot.ExchangeTimestamp,
        snapshot.BestBid,
        snapshot.BestAsk,
        snapshot.Spread,
        snapshot.Bids.Select(ToLevelResponse).ToArray(),
        snapshot.Asks.Select(ToLevelResponse).ToArray());

    private static OrderBookLevelResponse ToLevelResponse(OrderBookLevel level) =>
        new(level.Price, level.Amount);
}
