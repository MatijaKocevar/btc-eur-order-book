using BsgOrderBook.Web.Data;
using BsgOrderBook.Web.Domain;
using BsgOrderBook.Web.Exchange;

namespace BsgOrderBook.Web.Services;

public sealed class OrderBookIngestionService(
    ISnapshotAuditStore auditStore,
    OrderBookCache cache,
    IOrderBookUpdatePublisher publisher)
{
    public async Task<OrderBookSnapshot> IngestAsync(
        string rawJson,
        DateTimeOffset acquiredAtUtc,
        CancellationToken cancellationToken)
    {
        var snapshot = BitstampOrderBookParser.Parse(rawJson, acquiredAtUtc);

        return await IngestSnapshotAsync(snapshot, rawJson, cancellationToken);
    }

    public async Task<OrderBookSnapshot> IngestSnapshotAsync(
        OrderBookSnapshot snapshot,
        string rawJson,
        CancellationToken cancellationToken)
    {
        await auditStore.RecordAsync(snapshot, rawJson, cancellationToken);

        cache.Replace(snapshot);

        await publisher.PublishAsync(snapshot, cancellationToken);

        return snapshot;
    }
}
