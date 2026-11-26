using BsgOrderBook.Web.Domain;

namespace BsgOrderBook.Web.Data;

public interface ISnapshotAuditStore
{
    Task<long> RecordAsync(
        OrderBookSnapshot snapshot,
        string rawJson,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<SnapshotSummary>> GetRecentAsync(
        int limit,
        CancellationToken cancellationToken);
}
