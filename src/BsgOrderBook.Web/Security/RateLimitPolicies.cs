using System.Threading.RateLimiting;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;

namespace BsgOrderBook.Web.Security;

public static class RateLimitPolicies
{
    public const string Api = "api";
    public const string Quote = "quote";
    public const string Audit = "audit";
    public const string Hub = "hub";

    private const string ClientIpHeader = "CF-Connecting-IP";
    private const string ForwardedForHeader = "X-Forwarded-For";
    private const string UnknownClient = "unknown";

    public static RateLimitPartition<string> ApiPartition(HttpContext context) =>
        CreatePartition(context, permitLimit: 120);

    public static RateLimitPartition<string> QuotePartition(HttpContext context) =>
        CreatePartition(context, permitLimit: 120);

    public static RateLimitPartition<string> AuditPartition(HttpContext context) =>
        CreatePartition(context, permitLimit: 30);

    public static RateLimitPartition<string> HubPartition(HttpContext context) =>
        CreatePartition(context, permitLimit: 30);

    public static string ClientKey(HttpContext context) =>
        FirstHeaderValue(context, ClientIpHeader)
        ?? FirstHeaderValue(context, ForwardedForHeader)
        ?? context.Connection.RemoteIpAddress?.ToString()
        ?? UnknownClient;

    private static RateLimitPartition<string> CreatePartition(HttpContext context, int permitLimit) =>
        RateLimitPartition.GetFixedWindowLimiter(
            ClientKey(context),
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
            });

    private static string? FirstHeaderValue(HttpContext context, string headerName)
    {
        foreach (var headerValue in context.Request.Headers[headerName])
        {
            if (string.IsNullOrWhiteSpace(headerValue))
            {
                continue;
            }

            var firstValue = headerValue.Split(',')[0].Trim();

            if (firstValue.Length > 0)
            {
                return firstValue;
            }
        }

        return null;
    }
}
