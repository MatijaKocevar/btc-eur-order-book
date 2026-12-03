using BsgOrderBook.Web.Contracts;
using BsgOrderBook.Web.Security;
using BsgOrderBook.Web.Services;

using Microsoft.AspNetCore.RateLimiting;

namespace BsgOrderBook.Web.Api;

public static class QuoteEndpoints
{
    public static IEndpointRouteBuilder MapQuoteEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/quote", (decimal? amount, OrderBookCache cache) =>
        {
            if (amount is not { } requestedAmount
                || requestedAmount <= 0
                || requestedAmount > 1_000_000)
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["amount"] = ["Amount must be greater than zero and at most 1,000,000 BTC."]
                });
            }

            var snapshot = cache.Current;

            if (snapshot is null)
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status503ServiceUnavailable,
                    title: "Order book not ready");
            }

            var result = QuoteCalculator.Calculate(snapshot, requestedAmount);

            return Results.Ok(QuoteResponseMapper.FromResult(result));
        }).RequireRateLimiting(RateLimitPolicies.Quote);

        return app;
    }
}
