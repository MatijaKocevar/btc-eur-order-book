using System.Net;

using BsgOrderBook.Web.Services;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace BsgOrderBook.Tests.Security;

public sealed class RateLimitingTests
{
    private const int QuotePermitLimit = 120;

    [Fact]
    public async Task QuoteEndpoint_ExceedsPermitLimit_ReturnsTooManyRequests()
    {
        using var factory = new TestApplicationFactory();
        using var client = factory.CreateClient();

        await SendQuoteRequestsAsync(client, QuotePermitLimit);
        using var rejectedResponse = await client.GetAsync("/api/quote?amount=1");

        Assert.Equal(HttpStatusCode.TooManyRequests, rejectedResponse.StatusCode);
    }

    [Fact]
    public async Task RejectedQuote_ReturnsProblemJsonBody()
    {
        using var factory = new TestApplicationFactory();
        using var client = factory.CreateClient();

        await SendQuoteRequestsAsync(client, QuotePermitLimit);
        using var rejectedResponse = await client.GetAsync("/api/quote?amount=1");
        var body = await rejectedResponse.Content.ReadAsStringAsync();

        Assert.Equal("application/problem+json", rejectedResponse.Content.Headers.ContentType?.MediaType);
        Assert.Contains("Too many requests", body);
        Assert.DoesNotContain("Exception", body);
    }

    private static async Task SendQuoteRequestsAsync(HttpClient client, int requestCount)
    {
        for (var requestIndex = 0; requestIndex < requestCount; requestIndex++)
        {
            using var response = await client.GetAsync("/api/quote?amount=1");
            Assert.NotEqual(HttpStatusCode.TooManyRequests, response.StatusCode);
        }
    }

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
