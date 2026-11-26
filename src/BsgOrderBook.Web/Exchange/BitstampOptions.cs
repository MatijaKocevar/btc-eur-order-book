namespace BsgOrderBook.Web.Exchange;

public sealed class BitstampOptions
{
    public const string SectionName = "Bitstamp";

    public string BaseUrl { get; set; } = "https://www.bitstamp.net";
    public string Pair { get; set; } = "btceur";
    public int PollIntervalSeconds { get; set; } = 3;
}
