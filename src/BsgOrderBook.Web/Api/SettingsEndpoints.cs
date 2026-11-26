using BsgOrderBook.Web.Api.Contracts;
using BsgOrderBook.Web.Security;
using BsgOrderBook.Web.Services;

namespace BsgOrderBook.Web.Api;

public static class SettingsEndpoints
{
    public static IEndpointRouteBuilder MapSettingsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(
                "/api/settings",
                (OrderBookPublishSettings settings) =>
                    Results.Ok(new PublishIntervalResponse(settings.CurrentIntervalSeconds)))
            .RequireRateLimiting(RateLimitPolicies.Api);

        app.MapPut(
                "/api/settings",
                (PublishIntervalRequest request, OrderBookPublishSettings settings) =>
                {
                    if (!settings.TrySet(request.PublishIntervalSeconds))
                    {
                        return Results.ValidationProblem(new Dictionary<string, string[]>
                        {
                            ["publishIntervalSeconds"] = ["Allowed values are 1, 3, and 10 seconds."],
                        });
                    }

                    return Results.Ok(new PublishIntervalResponse(settings.CurrentIntervalSeconds));
                })
            .RequireRateLimiting(RateLimitPolicies.Api);

        return app;
    }
}
