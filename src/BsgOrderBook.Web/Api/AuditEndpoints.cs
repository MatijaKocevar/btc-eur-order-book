using BsgOrderBook.Web.Api.Contracts;
using BsgOrderBook.Web.Data;

namespace BsgOrderBook.Web.Api;

public static class AuditEndpoints
{
    public static IEndpointRouteBuilder MapAuditEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(
            "/api/audit/snapshots",
            async (int? limit, ISnapshotAuditStore store, CancellationToken cancellationToken) =>
            {
                var take = Math.Clamp(limit ?? 20, 1, 100);
                var snapshots = await store.GetRecentAsync(take, cancellationToken);

                return Results.Ok(snapshots
                    .Select(SnapshotSummaryResponse.FromSummary)
                    .ToArray());
            });

        return app;
    }
}
