using BsgOrderBook.Web.Data;
using BsgOrderBook.Web.Domain;
using BsgOrderBook.Web.Services;

namespace BsgOrderBook.Tests.Services;

public sealed class OrderBookIngestionServiceTests
{
    private const string ValidPayload = """
        {
          "timestamp": "1795725835",
          "bids": [
            ["55381.89", "0.02743599"]
          ],
          "asks": [
            ["55382.50", "0.04100000"]
          ]
        }
        """;

    private static readonly DateTimeOffset AcquiredAtUtc = new(2026, 11, 26, 20, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task IngestAsync_ValidPayload_StoresSnapshotAndUpdatesCache()
    {
        var auditStore = new FakeSnapshotAuditStore();
        var cache = new OrderBookCache();
        var publisher = new FakeOrderBookUpdatePublisher();
        var ingestion = new OrderBookIngestionService(auditStore, cache, publisher);

        var snapshot = await ingestion.IngestAsync(ValidPayload, AcquiredAtUtc, CancellationToken.None);

        Assert.Same(snapshot, cache.Current);
        Assert.Equal(AcquiredAtUtc, snapshot.AcquiredAtUtc);
        Assert.Equal(1795725835, snapshot.ExchangeTimestamp);
        var recorded = Assert.Single(auditStore.RecordedSnapshots);
        Assert.Same(snapshot, recorded.Snapshot);
        Assert.Equal(ValidPayload, recorded.RawJson);
    }

    [Fact]
    public async Task IngestAsync_AuditFailure_DoesNotUpdateCache()
    {
        var auditStore = new FakeSnapshotAuditStore
        {
            ExceptionToThrow = new InvalidOperationException("audit failed"),
        };
        var cache = new OrderBookCache();
        var publisher = new FakeOrderBookUpdatePublisher();
        var ingestion = new OrderBookIngestionService(auditStore, cache, publisher);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            ingestion.IngestAsync(ValidPayload, AcquiredAtUtc, CancellationToken.None));

        Assert.Null(cache.Current);
    }

    [Fact]
    public async Task IngestAsync_AuditFailure_DoesNotPublish()
    {
        var auditStore = new FakeSnapshotAuditStore
        {
            ExceptionToThrow = new InvalidOperationException("audit failed"),
        };
        var cache = new OrderBookCache();
        var publisher = new FakeOrderBookUpdatePublisher();
        var ingestion = new OrderBookIngestionService(auditStore, cache, publisher);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            ingestion.IngestAsync(ValidPayload, AcquiredAtUtc, CancellationToken.None));

        Assert.Empty(publisher.PublishedSnapshots);
    }

    [Fact]
    public async Task IngestAsync_ValidPayload_PublishesAuditedSnapshot()
    {
        var auditStore = new FakeSnapshotAuditStore();
        var cache = new OrderBookCache();
        var publisher = new FakeOrderBookUpdatePublisher();
        var ingestion = new OrderBookIngestionService(auditStore, cache, publisher);

        var snapshot = await ingestion.IngestAsync(ValidPayload, AcquiredAtUtc, CancellationToken.None);

        var audited = Assert.Single(auditStore.RecordedSnapshots);
        var published = Assert.Single(publisher.PublishedSnapshots);
        Assert.Same(audited.Snapshot, published);
        Assert.Same(snapshot, published);
    }

    [Fact]
    public async Task IngestAsync_ParseFailure_DoesNotCallAuditStore()
    {
        var auditStore = new FakeSnapshotAuditStore();
        var cache = new OrderBookCache();
        var publisher = new FakeOrderBookUpdatePublisher();
        var ingestion = new OrderBookIngestionService(auditStore, cache, publisher);

        await Assert.ThrowsAsync<FormatException>(() =>
            ingestion.IngestAsync("{}", AcquiredAtUtc, CancellationToken.None));

        Assert.Empty(auditStore.RecordedSnapshots);
        Assert.Null(cache.Current);
    }

    private sealed class FakeSnapshotAuditStore : ISnapshotAuditStore
    {
        public List<(OrderBookSnapshot Snapshot, string RawJson)> RecordedSnapshots { get; } = [];

        public Exception? ExceptionToThrow { get; init; }

        public Task<long> RecordAsync(
            OrderBookSnapshot snapshot,
            string rawJson,
            CancellationToken cancellationToken)
        {
            if (ExceptionToThrow is not null)
            {
                return Task.FromException<long>(ExceptionToThrow);
            }

            RecordedSnapshots.Add((snapshot, rawJson));
            return Task.FromResult((long)RecordedSnapshots.Count);
        }

        public Task<IReadOnlyList<SnapshotSummary>> GetRecentAsync(
            int limit,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<SnapshotSummary>>([]);
    }

    private sealed class FakeOrderBookUpdatePublisher : IOrderBookUpdatePublisher
    {
        public List<OrderBookSnapshot> PublishedSnapshots { get; } = [];

        public Task PublishAsync(OrderBookSnapshot snapshot, CancellationToken cancellationToken)
        {
            PublishedSnapshots.Add(snapshot);
            return Task.CompletedTask;
        }
    }
}
