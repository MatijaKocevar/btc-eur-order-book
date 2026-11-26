using BsgOrderBook.Web.Domain;
using BsgOrderBook.Web.Services;

namespace BsgOrderBook.Tests.Services;

public sealed class OrderBookCacheTests
{
    private static readonly DateTimeOffset AcquiredAtUtc = new(2026, 11, 26, 20, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Current_IsNullBeforeFirstSnapshot()
    {
        var cache = new OrderBookCache();

        Assert.Null(cache.Current);
    }

    [Fact]
    public void Replace_SwapsToLatestSnapshot()
    {
        var cache = new OrderBookCache();
        var first = CreateSnapshot(AcquiredAtUtc);
        var latest = CreateSnapshot(AcquiredAtUtc.AddSeconds(3));

        cache.Replace(first);
        Assert.Same(first, cache.Current);

        cache.Replace(latest);

        Assert.Same(latest, cache.Current);
    }

    private static OrderBookSnapshot CreateSnapshot(DateTimeOffset acquiredAtUtc) =>
        new(acquiredAtUtc, ExchangeTimestamp: 0, Bids: [], Asks: []);
}
