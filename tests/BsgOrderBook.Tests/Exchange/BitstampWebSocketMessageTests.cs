using System.Text.Json;

using BsgOrderBook.Web.Exchange;

namespace BsgOrderBook.Tests.Exchange;

public sealed class BitstampWebSocketMessageTests
{
    [Fact]
    public void Deserialize_DataEvent_ReturnsOrderBookPayload()
    {
        const string json = """
        {
          "event": "data",
          "channel": "order_book_btceur",
          "data": {
            "timestamp": "1795725835",
            "microtimestamp": "1795725835008433",
            "bids": [["55381.94", "0.08230790"]],
            "asks": [["55382.12", "0.01400000"]]
          }
        }
        """;

        var message = JsonSerializer.Deserialize<BitstampWebSocketMessage>(json);

        Assert.NotNull(message);
        Assert.Equal("data", message.Event);
        Assert.Equal("order_book_btceur", message.Channel);
        Assert.NotNull(message.Data);
        Assert.Single(message.Data.Bids!);
        Assert.Single(message.Data.Asks!);
    }

    [Fact]
    public void Deserialize_SubscriptionEvent_LeavesDataEmpty()
    {
        const string json = """
        {
          "event": "bts:subscription_succeeded",
          "channel": "order_book_btceur",
          "data": {}
        }
        """;

        var message = JsonSerializer.Deserialize<BitstampWebSocketMessage>(json);

        Assert.NotNull(message);
        Assert.Equal("bts:subscription_succeeded", message.Event);
        Assert.NotNull(message.Data);
        Assert.Null(message.Data.Bids);
        Assert.Null(message.Data.Asks);
    }
}
