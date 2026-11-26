using BsgOrderBook.Web.Exchange;

using Microsoft.Extensions.Options;

namespace BsgOrderBook.Web.Services;

public sealed class BitstampPollingService(
    IBitstampClient client,
    OrderBookIngestionService ingestion,
    IOptions<BitstampOptions> options,
    TimeProvider timeProvider,
    ILogger<BitstampPollingService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(
            TimeSpan.FromSeconds(options.Value.PollIntervalSeconds));

        do
        {
            await PollOnceAsync(stoppingToken);
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task PollOnceAsync(CancellationToken cancellationToken)
    {
        try
        {
            var rawJson = await client.GetRawOrderBookAsync(cancellationToken);
            var snapshot = await ingestion.IngestAsync(
                rawJson,
                timeProvider.GetUtcNow(),
                cancellationToken);

            logger.LogInformation(
                "Ingested order book snapshot with {BidCount} bids and {AskCount} asks",
                snapshot.Bids.Count,
                snapshot.Asks.Count);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to ingest order book snapshot");
        }
    }
}
