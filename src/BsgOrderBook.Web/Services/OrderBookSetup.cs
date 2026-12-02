namespace BsgOrderBook.Web.Services;

public static class OrderBookSetup
{
    public static IServiceCollection AddOrderBookServices(this IServiceCollection services) =>
        services
            .AddSingleton<OrderBookCache>()
            .AddSingleton<OrderBookPublishSettings>()
            .AddSingleton<OrderBookIngestionService>()
            .AddSingleton<IOrderBookUpdatePublisher, SignalROrderBookPublisher>()
            .AddHostedService<BitstampWebSocketService>()
            .AddSingleton<TimeProvider>(TimeProvider.System);
}
