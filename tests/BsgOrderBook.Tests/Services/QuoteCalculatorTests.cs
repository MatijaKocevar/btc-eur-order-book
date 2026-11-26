using BsgOrderBook.Web.Domain;
using BsgOrderBook.Web.Services;

namespace BsgOrderBook.Tests.Services;

public sealed class QuoteCalculatorTests
{
    private static readonly DateTimeOffset AcquiredAtUtc = new(2026, 11, 26, 20, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Calculate_SpansMultipleAskLevels_ReturnsWeightedTotal()
    {
        var book = CreateFigureTwoBook();

        var result = QuoteCalculator.Calculate(book, 10m);

        Assert.Equal(30_900m, result.TotalEur);
        Assert.Equal(3_090m, result.AveragePriceEur);
        Assert.Equal(3_300m, result.WorstPriceEur);
        Assert.True(result.IsFullyFilled);
        Assert.Equal(2, result.Fills.Count);
        Assert.Equal(7m, result.Fills[0].Btc);
        Assert.Equal(3m, result.Fills[1].Btc);
        Assert.Equal(book.AcquiredAtUtc, result.SnapshotAcquiredAtUtc);
    }

    private static OrderBookSnapshot CreateFigureTwoBook() =>
        new(
            AcquiredAtUtc,
            ExchangeTimestamp: 0,
            Bids: [],
            Asks: [new(3_000m, 7m), new(3_300m, 4m), new(3_500m, 9m)]);
}
