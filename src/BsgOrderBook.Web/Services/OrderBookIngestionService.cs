using BsgOrderBook.Web.Data;
using BsgOrderBook.Web.Domain;
using BsgOrderBook.Web.Exchange;

namespace BsgOrderBook.Web.Services;

public sealed class OrderBookIngestionService(
    ISnapshotAuditStore auditStore,
    OrderBookCache cache)
{
    public async Task<OrderBookSnapshot> IngestAsync(
        string rawJson,
        DateTimeOffset acquiredAtUtc,
        CancellationToken cancellationToken)
    {
        var snapshot = BitstampOrderBookParser.Parse(rawJson, acquiredAtUtc);

        await auditStore.RecordAsync(snapshot, rawJson, cancellationToken);

        cache.Replace(snapshot);

        return snapshot;
    }
}
