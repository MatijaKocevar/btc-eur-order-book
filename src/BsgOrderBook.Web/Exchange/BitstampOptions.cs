namespace BsgOrderBook.Web.Exchange;

public sealed class BitstampOptions
{
    public const string SectionName = "Bitstamp";

    public string WebSocketUrl { get; set; } = "wss://ws.bitstamp.net";
    public string Pair { get; set; } = "btceur";
    public double PublishIntervalSeconds { get; set; } = 1;
}
