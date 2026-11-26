using BsgOrderBook.Web.Exchange;

using Microsoft.Extensions.Options;

namespace BsgOrderBook.Web.Services;

public sealed class OrderBookPublishSettings
{
    public static readonly int[] AllowedIntervals = [1, 3, 10];

    private int _currentIntervalSeconds;

    public OrderBookPublishSettings(IOptions<BitstampOptions> options)
    {
        _currentIntervalSeconds = AllowedIntervals.Contains(options.Value.PublishIntervalSeconds)
            ? options.Value.PublishIntervalSeconds
            : 1;
    }

    public int CurrentIntervalSeconds => Volatile.Read(ref _currentIntervalSeconds);

    public bool TrySet(int seconds)
    {
        if (!AllowedIntervals.Contains(seconds))
        {
            return false;
        }

        Volatile.Write(ref _currentIntervalSeconds, seconds);
        return true;
    }
}
