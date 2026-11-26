using BsgOrderBook.Web.Domain;

namespace BsgOrderBook.Tests.Domain;

public class OrderBookSnapshotTests
{
    [Fact]
    public void BestBid_NonEmptyBids_ReturnsFirstBidPrice()
    {
        var book = CreateBook();

        Assert.Equal(55_381.94m, book.BestBid);
    }

    [Fact]
    public void BestAsk_NonEmptyAsks_ReturnsFirstAskPrice()
    {
        var book = CreateBook();

        Assert.Equal(55_382.12m, book.BestAsk);
    }

    [Fact]
    public void Spread_BothSidesPresent_ReturnsAskMinusBid()
    {
        var book = CreateBook();

        Assert.Equal(0.18m, book.Spread);
    }

    [Fact]
    public void BestBid_EmptyBids_ReturnsNull()
    {
        var book = CreateBook() with { Bids = [] };

        Assert.Null(book.BestBid);
    }

    [Fact]
    public void BestAsk_EmptyAsks_ReturnsNull()
    {
        var book = CreateBook() with { Asks = [] };

        Assert.Null(book.BestAsk);
    }

    [Fact]
    public void Spread_EmptySide_ReturnsNull()
    {
        var book = CreateBook() with { Asks = [] };

        Assert.Null(book.Spread);
    }

    [Fact]
    public void OrderBookSnapshot_ConstructedWithValues_KeepsValuesUnchanged()
    {
        var acquiredAtUtc = new DateTimeOffset(2026, 11, 26, 20, 0, 0, TimeSpan.Zero);
        OrderBookLevel[] bids = [new(55_381.94m, 0.08m), new(55_381.89m, 0.02m)];
        OrderBookLevel[] asks = [new(55_382.12m, 0.01m), new(55_382.50m, 0.04m)];

        var book = new OrderBookSnapshot(acquiredAtUtc, 1795725600, bids, asks);

        Assert.Equal(acquiredAtUtc, book.AcquiredAtUtc);
        Assert.Equal(1795725600, book.ExchangeTimestamp);
        Assert.Same(bids, book.Bids);
        Assert.Same(asks, book.Asks);
    }

    private static OrderBookSnapshot CreateBook() => new(
        new DateTimeOffset(2026, 11, 26, 20, 0, 0, TimeSpan.Zero),
        1795725600,
        [new(55_381.94m, 0.08m), new(55_381.89m, 0.02m)],
        [new(55_382.12m, 0.01m), new(55_382.50m, 0.04m)]);
}
