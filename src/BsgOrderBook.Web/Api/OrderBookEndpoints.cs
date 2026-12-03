using BsgOrderBook.Web.Contracts;
using BsgOrderBook.Web.Security;
using BsgOrderBook.Web.Services;

using Microsoft.AspNetCore.RateLimiting;

namespace BsgOrderBook.Web.Api;

public static class OrderBookEndpoints
{
    public static IEndpointRouteBuilder MapOrderBookEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/order-book", (OrderBookCache cache) =>
        {
            var snapshot = cache.Current;

            if (snapshot is null)
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status503ServiceUnavailable,
                    title: "Order book not ready");
            }

            return Results.Ok(OrderBookResponseMapper.FromSnapshot(snapshot));
        }).RequireRateLimiting(RateLimitPolicies.Api);

        return app;
    }
}
