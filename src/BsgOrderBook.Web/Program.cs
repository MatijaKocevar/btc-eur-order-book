using System.Text.Json;
using System.Threading.RateLimiting;

using BsgOrderBook.Web.Api;
using BsgOrderBook.Web.Data;
using BsgOrderBook.Web.Exchange;
using BsgOrderBook.Web.Hubs;
using BsgOrderBook.Web.Security;
using BsgOrderBook.Web.Services;

using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.AddServerHeader = false;
    options.Limits.MaxRequestBodySize = 64 * 1024;
    options.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(10);
});

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddRateLimiter(options =>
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

builder.Services.AddProblemDetails();

builder.Services.Configure<BitstampOptions>(
    builder.Configuration.GetSection(BitstampOptions.SectionName));

builder.Services.AddHttpClient<IBitstampClient, BitstampClient>((serviceProvider, httpClient) =>
{
    var options = serviceProvider.GetRequiredService<IOptions<BitstampOptions>>().Value;
    httpClient.BaseAddress = new Uri($"{options.BaseUrl.TrimEnd('/')}/");
    httpClient.Timeout = TimeSpan.FromSeconds(10);
    httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("BsgOrderBook/1.0");
});

builder.Services.AddDbContextFactory<AuditDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Audit")));

builder.Services.AddSingleton<ISnapshotAuditStore, SnapshotAuditStore>();

builder.Services.AddSingleton<OrderBookCache>();
builder.Services.AddSingleton<OrderBookIngestionService>();

builder.Services
    .AddSignalR(options =>
    {
        options.EnableDetailedErrors = false;
        options.MaximumReceiveMessageSize = 32 * 1024;
        options.KeepAliveInterval = TimeSpan.FromSeconds(15);
        options.ClientTimeoutInterval = TimeSpan.FromSeconds(30);
    })
    .AddJsonProtocol(options =>
        options.PayloadSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase);

builder.Services.AddSingleton<IOrderBookUpdatePublisher, SignalROrderBookPublisher>();

builder.Services.AddHostedService<BitstampPollingService>();
builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);

var app = builder.Build();

app.UseForwardedHeaders();
app.UseMiddleware<SecurityHeadersMiddleware>();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler();
}

app.UseRouting();
app.UseRateLimiter();

app.UseDefaultFiles();
app.UseStaticFiles();

if (!app.Environment.IsEnvironment("Testing"))
{
    using var db = await app.Services
        .GetRequiredService<IDbContextFactory<AuditDbContext>>()
        .CreateDbContextAsync();

    await db.Database.MigrateAsync();
}

app.MapOrderBookEndpoints();
app.MapQuoteEndpoints();
app.MapAuditEndpoints();
app.MapHub<OrderBookHub>("/hubs/order-book")
    .RequireRateLimiting(RateLimitPolicies.Hub);

app.Run();

public partial class Program;
