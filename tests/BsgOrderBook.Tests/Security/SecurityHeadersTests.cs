using BsgOrderBook.Web.Services;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace BsgOrderBook.Tests.Security;

public sealed class SecurityHeadersTests
{
    [Fact]
    public async Task Response_ContainsSecurityHeaders()
    {
        using var factory = new TestApplicationFactory();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/api/quote?amount=1");

        Assert.Equal("max-age=31536000; includeSubDomains", GetHeader(response, "Strict-Transport-Security"));
        Assert.Equal("nosniff", GetHeader(response, "X-Content-Type-Options"));
        Assert.Equal("DENY", GetHeader(response, "X-Frame-Options"));
        Assert.Equal("strict-origin-when-cross-origin", GetHeader(response, "Referrer-Policy"));
        Assert.Equal("camera=(), microphone=(), geolocation=()", GetHeader(response, "Permissions-Policy"));

        var contentSecurityPolicy = GetHeader(response, "Content-Security-Policy");
        Assert.Contains("default-src 'self'", contentSecurityPolicy);
        Assert.Contains("script-src 'self'", contentSecurityPolicy);
        Assert.Contains("frame-ancestors 'none'", contentSecurityPolicy);
    }

    [Fact]
    public async Task OrderBookApi_SetsCacheControlNoStore()
    {
        using var factory = new TestApplicationFactory();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/api/order-book");

        Assert.Equal("no-store", response.Headers.CacheControl?.ToString());
    }

    private static string GetHeader(HttpResponseMessage response, string headerName) =>
        response.Headers.TryGetValues(headerName, out var values)
            ? string.Join(", ", values)
            : string.Empty;

    private sealed class TestApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services =>
            {
                var pollingService = services.SingleOrDefault(
                    descriptor => descriptor.ImplementationType == typeof(BitstampWebSocketService));

                if (pollingService is not null)
                {
                    services.Remove(pollingService);
                }
            });
        }
    }
}
