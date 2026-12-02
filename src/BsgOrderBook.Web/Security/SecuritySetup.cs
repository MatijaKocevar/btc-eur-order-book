using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;

namespace BsgOrderBook.Web.Security;

public static class SecuritySetup
{
    public static IWebHostBuilder ConfigureSecureHost(this IWebHostBuilder webHost) =>
        webHost.ConfigureKestrel(options =>
        {
            options.AddServerHeader = false;
            options.Limits.MaxRequestBodySize = 64 * 1024;
            options.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(10);
        });

    public static IServiceCollection AddOrderBookSecurity(this IServiceCollection services)
    {
        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders =
                ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
        });

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.OnRejected = async (context, cancellationToken) =>
                await Results
                    .Problem(
                        statusCode: StatusCodes.Status429TooManyRequests,
                        title: "Too many requests")
                    .ExecuteAsync(context.HttpContext);

            options.AddPolicy(RateLimitPolicies.Api, RateLimitPolicies.ApiPartition);
            options.AddPolicy(RateLimitPolicies.Quote, RateLimitPolicies.QuotePartition);
            options.AddPolicy(RateLimitPolicies.Audit, RateLimitPolicies.AuditPartition);
            options.AddPolicy(RateLimitPolicies.Hub, RateLimitPolicies.HubPartition);
        });

        return services;
    }
}
