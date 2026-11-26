using BsgOrderBook.Web.Domain;
using BsgOrderBook.Web.Exchange;

namespace BsgOrderBook.Tests.Exchange;

public class BitstampOrderBookParserTests
{
    private static readonly DateTimeOffset AcquiredAtUtc = new(2026, 11, 26, 20, 0, 0, TimeSpan.Zero);

    private const string ValidPayload = """
        {
          "timestamp": "1795725835",
          "microtimestamp": "1795725835008433",
          "bids": [
            ["55381.89", "0.02743599"],
            ["55381.94", "0.08230790"]
          ],
          "asks": [
            ["55382.50", "0.04100000"],
            ["55382.12", "0.01400000"]
          ]
        }
        """;

    [Fact]
    public void Parse_UnsortedLevels_SortsBidsDescendingAndAsksAscending()
    {
        var snapshot = BitstampOrderBookParser.Parse(ValidPayload, AcquiredAtUtc);

        Assert.Equal(
            [
                new OrderBookLevel(55_381.94m, 0.08230790m),
                new OrderBookLevel(55_381.89m, 0.02743599m),
            ],
            snapshot.Bids);
        Assert.Equal(
            [
                new OrderBookLevel(55_382.12m, 0.01400000m),
                new OrderBookLevel(55_382.50m, 0.04100000m),
            ],
            snapshot.Asks);
    }

    [Fact]
    public void Parse_ValidPayload_ReturnsTimestampAndAcquiredAt()
    {
        var snapshot = BitstampOrderBookParser.Parse(ValidPayload, AcquiredAtUtc);

        Assert.Equal(1795725835, snapshot.ExchangeTimestamp);
        Assert.Equal(AcquiredAtUtc, snapshot.AcquiredAtUtc);
    }

    [Theory]
    [InlineData("""{"bids": [["55381.94"]], "asks": []}""")]
    [InlineData("""{"bids": [["not-a-price", "1.0"]], "asks": []}""")]
    [InlineData("""{"bids": [["1.0", "not-an-amount"]], "asks": []}""")]
    [InlineData("""{"bids": [["0", "1.0"]], "asks": []}""")]
    [InlineData("""{"bids": [["-1.0", "1.0"]], "asks": []}""")]
    [InlineData("""{"bids": [["1.0", "0"]], "asks": []}""")]
    [InlineData("""{"bids": [["1.0", "-1.0"]], "asks": []}""")]
    public void Parse_InvalidBidLevel_ThrowsFormatException(string json)
    {
        Assert.Throws<FormatException>(() => BitstampOrderBookParser.Parse(json, AcquiredAtUtc));
    }

    [Theory]
    [InlineData("""{"bids": [], "asks": [["55382.12"]]}""")]
    [InlineData("""{"bids": [], "asks": [["0", "1.0"]]}""")]
    [InlineData("""{"bids": [], "asks": [["1.0", "-1.0"]]}""")]
    public void Parse_InvalidAskLevel_ThrowsFormatException(string json)
    {
        Assert.Throws<FormatException>(() => BitstampOrderBookParser.Parse(json, AcquiredAtUtc));
    }

    [Fact]
    public void Parse_MissingBids_ThrowsFormatException()
    {
        const string json = """{"timestamp": "1795725835", "asks": []}""";

        Assert.Throws<FormatException>(() => BitstampOrderBookParser.Parse(json, AcquiredAtUtc));
    }

    [Fact]
    public void Parse_MissingAsks_ThrowsFormatException()
    {
        const string json = """{"timestamp": "1795725835", "bids": []}""";

        Assert.Throws<FormatException>(() => BitstampOrderBookParser.Parse(json, AcquiredAtUtc));
    }

    [Fact]
    public void Parse_MissingTimestamp_UsesZero()
    {
        const string json = """{"bids": [], "asks": []}""";

        var snapshot = BitstampOrderBookParser.Parse(json, AcquiredAtUtc);

        Assert.Equal(0, snapshot.ExchangeTimestamp);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-timestamp")]
    public void Parse_InvalidTimestamp_UsesZero(string timestamp)
    {
        string json = $$"""{"timestamp": "{{timestamp}}", "bids": [], "asks": []}""";

        var snapshot = BitstampOrderBookParser.Parse(json, AcquiredAtUtc);

        Assert.Equal(0, snapshot.ExchangeTimestamp);
    }
}
