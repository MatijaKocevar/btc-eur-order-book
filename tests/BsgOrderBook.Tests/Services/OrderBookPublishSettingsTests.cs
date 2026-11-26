using BsgOrderBook.Web.Exchange;
using BsgOrderBook.Web.Services;

using Microsoft.Extensions.Options;

namespace BsgOrderBook.Tests.Services;

public sealed class OrderBookPublishSettingsTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(10)]
    public void Constructor_AllowedConfiguredInterval_UsesIt(int interval)
    {
        var settings = CreateSettings(interval);

        Assert.Equal(interval, settings.CurrentIntervalSeconds);
    }

    [Fact]
    public void Constructor_InvalidConfiguredInterval_FallsBackToOneSecond()
    {
        var settings = CreateSettings(2);

        Assert.Equal(1, settings.CurrentIntervalSeconds);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(10)]
    public void TrySet_AllowedInterval_UpdatesValue(int interval)
    {
        var settings = CreateSettings(1);

        Assert.True(settings.TrySet(interval));
        Assert.Equal(interval, settings.CurrentIntervalSeconds);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(11)]
    public void TrySet_DisallowedInterval_KeepsCurrentValue(int interval)
    {
        var settings = CreateSettings(3);

        Assert.False(settings.TrySet(interval));
        Assert.Equal(3, settings.CurrentIntervalSeconds);
    }

    private static OrderBookPublishSettings CreateSettings(int interval) =>
        new(Options.Create(new BitstampOptions { PublishIntervalSeconds = interval }));
}
