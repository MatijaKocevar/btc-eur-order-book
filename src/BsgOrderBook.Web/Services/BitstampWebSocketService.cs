using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading;

using BsgOrderBook.Web.Domain;
using BsgOrderBook.Web.Exchange;

using Microsoft.Extensions.Options;

namespace BsgOrderBook.Web.Services;

public sealed class BitstampWebSocketService(
    OrderBookIngestionService ingestion,
    IOptions<BitstampOptions> options,
    OrderBookPublishSettings publishSettings,
    TimeProvider timeProvider,
    ILogger<BitstampWebSocketService> logger) : BackgroundService
{
    private const int ReceiveBufferSize = 16 * 1024;
    private const int PayloadPrefixLength = 80;
    private const int ReconnectDelaySeconds = 2;

    private readonly Lock _pendingLock = new();
    private PendingSnapshot? _pending;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Task receiveTask = ReceiveLoopAsync(stoppingToken);
        Task publishTask = PublishLoopAsync(stoppingToken);

        await Task.WhenAll(receiveTask, publishTask);
    }

    private async Task ReceiveLoopAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var socket = new ClientWebSocket();
                socket.Options.KeepAliveInterval = TimeSpan.FromSeconds(20);

                await socket.ConnectAsync(new Uri(options.Value.WebSocketUrl), stoppingToken);
                await SubscribeAsync(socket, stoppingToken);
                await ReceiveMessagesAsync(socket, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Bitstamp WebSocket connection failed");
            }

            await Task.Delay(TimeSpan.FromSeconds(ReconnectDelaySeconds), stoppingToken);
        }
    }

    private async Task SubscribeAsync(ClientWebSocket socket, CancellationToken cancellationToken)
    {
        string channel = $"order_book_{options.Value.Pair.ToLowerInvariant()}";
        string payload = JsonSerializer.Serialize(new
        {
            @event = "bts:subscribe",
            data = new { channel },
        });

        byte[] bytes = Encoding.UTF8.GetBytes(payload);
        await socket.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, cancellationToken);
        logger.LogInformation("Subscribed to Bitstamp channel {Channel}", channel);
    }

    private async Task ReceiveMessagesAsync(ClientWebSocket socket, CancellationToken cancellationToken)
    {
        byte[] buffer = new byte[ReceiveBufferSize];

        while (socket.State == WebSocketState.Open && !cancellationToken.IsCancellationRequested)
        {
            using var message = new MemoryStream();

            WebSocketReceiveResult result;
            do
            {
                result = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), cancellationToken);

                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await socket.CloseOutputAsync(
                        WebSocketCloseStatus.NormalClosure,
                        "Closing",
                        cancellationToken);
                    return;
                }

                message.Write(buffer, 0, result.Count);
            }
            while (!result.EndOfMessage);

            HandleMessage(Encoding.UTF8.GetString(message.ToArray()));
        }
    }

    private void HandleMessage(string rawJson)
    {
        BitstampWebSocketMessage? message;

        try
        {
            message = JsonSerializer.Deserialize<BitstampWebSocketMessage>(rawJson);
        }
        catch (JsonException exception)
        {
            logger.LogWarning(exception, "Bitstamp WebSocket message could not be parsed");
            return;
        }

        if (message?.Event != "data" || message.Data is null)
        {
            return;
        }

        try
        {
            string payloadPrefix = rawJson.Length <= PayloadPrefixLength
                ? rawJson
                : rawJson[..PayloadPrefixLength];
            var snapshot = BitstampOrderBookParser.Parse(
                message.Data,
                timeProvider.GetUtcNow(),
                payloadPrefix);

            lock (_pendingLock)
            {
                _pending = new PendingSnapshot(snapshot, rawJson);
            }
        }
        catch (FormatException exception)
        {
            logger.LogWarning(exception, "Bitstamp WebSocket order book was malformed");
        }
    }

    private async Task PublishLoopAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(250));
        TimeSpan tolerance = TimeSpan.FromMilliseconds(100);
        var lastPublishedAt = DateTimeOffset.MinValue;

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            DateTimeOffset now = timeProvider.GetUtcNow();
            TimeSpan interval = TimeSpan.FromSeconds(publishSettings.CurrentIntervalSeconds);

            if (now - lastPublishedAt < interval - tolerance)
            {
                continue;
            }

            PendingSnapshot? pending;

            lock (_pendingLock)
            {
                pending = _pending;
                _pending = null;
            }

            if (pending is null)
            {
                continue;
            }

            try
            {
                var snapshot = await ingestion.IngestSnapshotAsync(
                    pending.Snapshot,
                    pending.RawJson,
                    stoppingToken);

                lastPublishedAt = now;

                logger.LogInformation(
                    "Published order book snapshot with {BidCount} bids and {AskCount} asks",
                    snapshot.Bids.Count,
                    snapshot.Asks.Count);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Failed to publish order book snapshot");
            }
        }
    }

    private sealed record PendingSnapshot(OrderBookSnapshot Snapshot, string RawJson);
}
