using System.Text.Json;

using BsgOrderBook.Web.Api;
using BsgOrderBook.Web.Data;
using BsgOrderBook.Web.Exchange;
using BsgOrderBook.Web.Hubs;
using BsgOrderBook.Web.Services;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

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
    .AddSignalR()
    .AddJsonProtocol(options =>
        options.PayloadSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase);

builder.Services.AddSingleton<IOrderBookUpdatePublisher, SignalROrderBookPublisher>();

builder.Services.AddHostedService<BitstampPollingService>();
builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

using (var db = await app.Services
    .GetRequiredService<IDbContextFactory<AuditDbContext>>()
    .CreateDbContextAsync())
{
    await db.Database.MigrateAsync();
}

app.MapOrderBookEndpoints();
app.MapQuoteEndpoints();
app.MapAuditEndpoints();
app.MapHub<OrderBookHub>("/hubs/order-book");

app.Run();
