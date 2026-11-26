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

    [Fact]
    public void Calculate_ExactBestLevel_ReturnsSingleFill()
    {
        var book = CreateFigureTwoBook();

        var result = QuoteCalculator.Calculate(book, 7m);

        Assert.Equal(21_000m, result.TotalEur);
        Assert.Equal(3_000m, result.AveragePriceEur);
        Assert.Equal(3_000m, result.WorstPriceEur);
        Assert.True(result.IsFullyFilled);
        Assert.Single(result.Fills);
        Assert.Equal(7m, result.Fills[0].Btc);
    }

    [Fact]
    public void Calculate_MoreThanAvailable_ReturnsPartialQuote()
    {
        var book = CreateFigureTwoBook();

        var result = QuoteCalculator.Calculate(book, 25m);

        Assert.Equal(20m, result.FilledBtc);
        Assert.Equal(65_700m, result.TotalEur);
        Assert.Equal(3_285m, result.AveragePriceEur);
        Assert.Equal(3_500m, result.WorstPriceEur);
        Assert.False(result.IsFullyFilled);
    }

    [Fact]
    public void Calculate_EmptyAsks_ReturnsZeroAndNotFullyFilled()
    {
        var book = new OrderBookSnapshot(
            AcquiredAtUtc,
            ExchangeTimestamp: 0,
            Bids: [],
            Asks: []);

        var result = QuoteCalculator.Calculate(book, 5m);

        Assert.Equal(0m, result.FilledBtc);
        Assert.Equal(0m, result.TotalEur);
        Assert.Equal(0m, result.AveragePriceEur);
        Assert.Null(result.WorstPriceEur);
        Assert.False(result.IsFullyFilled);
        Assert.Empty(result.Fills);
    }

    [Fact]
    public void Calculate_ZeroAmount_Throws()
    {
        var book = CreateFigureTwoBook();

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => QuoteCalculator.Calculate(book, 0m));

        Assert.Equal("requestedBtc", exception.ParamName);
    }

    [Fact]
    public void Calculate_NegativeAmount_Throws()
    {
        var book = CreateFigureTwoBook();

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => QuoteCalculator.Calculate(book, -1m));

        Assert.Equal("requestedBtc", exception.ParamName);
    }

    [Fact]
    public void Calculate_DecimalAmounts_DoesNotLosePrecision()
    {
        var book = new OrderBookSnapshot(
            AcquiredAtUtc,
            ExchangeTimestamp: 0,
            Bids: [],
            Asks: [new(3_000.1m, 0.12m), new(3_000.2m, 0.08m)]);

        var result = QuoteCalculator.Calculate(book, 0.2m);

        Assert.Equal(0.2m, result.FilledBtc);
        Assert.Equal(600.028m, result.TotalEur);
        Assert.Equal(3_000.14m, result.AveragePriceEur);
        Assert.Equal(3_000.2m, result.WorstPriceEur);
        Assert.True(result.IsFullyFilled);
    }

    private static OrderBookSnapshot CreateFigureTwoBook() =>
        new(
            AcquiredAtUtc,
            ExchangeTimestamp: 0,
            Bids: [],
            Asks: [new(3_000m, 7m), new(3_300m, 4m), new(3_500m, 9m)]);
}
