using BsgOrderBook.Web.Data;
using BsgOrderBook.Web.Domain;

using Microsoft.EntityFrameworkCore;

namespace BsgOrderBook.Tests.Data;

public sealed class SnapshotAuditStoreTests
{
    private const string ExchangePayloadJson =
        "{\"bids\":[[\"50000\",\"1.5\"]],\"asks\":[[\"50100\",\"2.5\"]]}";

    private static readonly DateTimeOffset AcquiredAtUtc =
        new(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);

    [Fact]
    public async Task RecordAsync_StoresSnapshot_ReturnsSummary()
    {
        var options = CreateOptions();
        var store = CreateStore(options);

        var id = await store.RecordAsync(
            CreateSnapshot(AcquiredAtUtc, bids: [new OrderBookLevel(50_000m, 1.5m)], asks: [new OrderBookLevel(50_100m, 2.5m)]),
            ExchangePayloadJson,
            CancellationToken.None);

        var recent = await store.GetRecentAsync(10, CancellationToken.None);

        var expected = new SnapshotSummary(
            id,
            AcquiredAtUtc,
            1_767_000_000,
            1,
            1,
            50_000m,
            50_100m);
        Assert.Equal([expected], recent);
    }

    [Fact]
    public async Task RecordAsync_StoresRawPayloadAndSideCounts()
    {
        var options = CreateOptions();
        var store = CreateStore(options);

        await store.RecordAsync(
            CreateSnapshot(
                AcquiredAtUtc,
                bids: [new OrderBookLevel(50_000m, 1.5m), new OrderBookLevel(49_900m, 2m)],
                asks: [new OrderBookLevel(50_100m, 2.5m)]),
            ExchangePayloadJson,
            CancellationToken.None);

        await using var db = new AuditDbContext(options);
        var stored = await db.OrderBookSnapshots.SingleAsync();

        Assert.Equal(ExchangePayloadJson, stored.PayloadJson);
        Assert.Equal(2, stored.BidCount);
        Assert.Equal(1, stored.AskCount);
    }

    [Fact]
    public async Task GetRecentAsync_TwoSnapshots_ReturnsNewestFirst()
    {
        var options = CreateOptions();
        var store = CreateStore(options);
        var older = AcquiredAtUtc;
        var newer = AcquiredAtUtc.AddMinutes(1);

        await store.RecordAsync(CreateSnapshot(older), "{}", CancellationToken.None);
        await store.RecordAsync(CreateSnapshot(newer), "{}", CancellationToken.None);

        var recent = await store.GetRecentAsync(10, CancellationToken.None);

        Assert.Equal([newer, older], recent.Select(x => x.AcquiredAtUtc));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task GetRecentAsync_EmptySide_ReturnsNullBestPrice(bool isEmptyBids)
    {
        var options = CreateOptions();
        var store = CreateStore(options);
        var snapshot = isEmptyBids
            ? CreateSnapshot(AcquiredAtUtc, bids: [], asks: [new OrderBookLevel(50_100m, 2.5m)])
            : CreateSnapshot(AcquiredAtUtc, bids: [new OrderBookLevel(50_000m, 1.5m)], asks: []);

        await store.RecordAsync(snapshot, "{}", CancellationToken.None);

        var summary = Assert.Single(await store.GetRecentAsync(10, CancellationToken.None));

        Assert.Equal(isEmptyBids ? null : 50_000m, summary.BestBid);
        Assert.Equal(isEmptyBids ? 50_100m : null, summary.BestAsk);
    }

    private static SnapshotAuditStore CreateStore(DbContextOptions<AuditDbContext> options) =>
        new(new AuditDbContextFactory(options));

    private static DbContextOptions<AuditDbContext> CreateOptions() =>
        new DbContextOptionsBuilder<AuditDbContext>()
            .UseInMemoryDatabase($"Audit-{Guid.NewGuid()}")
            .Options;

    private static OrderBookSnapshot CreateSnapshot(
        DateTimeOffset acquiredAtUtc,
        IReadOnlyList<OrderBookLevel>? bids = null,
        IReadOnlyList<OrderBookLevel>? asks = null) =>
        new(
            acquiredAtUtc,
            ExchangeTimestamp: 1_767_000_000,
            bids ?? [],
            asks ?? []);

    private sealed class AuditDbContextFactory(DbContextOptions<AuditDbContext> options)
        : IDbContextFactory<AuditDbContext>
    {
        public AuditDbContext CreateDbContext() => new(options);

        public Task<AuditDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(CreateDbContext());
    }
}
