using BsgOrderBook.Web.Api;
using BsgOrderBook.Web.Data;
using BsgOrderBook.Web.Exchange;
using BsgOrderBook.Web.Hubs;
using BsgOrderBook.Web.Security;
using BsgOrderBook.Web.Services;

using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureSecureHost();

builder.Services
    .AddOrderBookSecurity()
    .AddProblemDetails()
    .Configure<BitstampOptions>(builder.Configuration.GetSection(BitstampOptions.SectionName))
    .AddAuditPersistence(builder.Configuration)
    .AddOrderBookSignalR()
    .AddOrderBookServices();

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
app.MapSettingsEndpoints();
app.MapHub<OrderBookHub>("/hubs/order-book")
    .RequireRateLimiting(RateLimitPolicies.Hub);

app.Run();

public partial class Program;
