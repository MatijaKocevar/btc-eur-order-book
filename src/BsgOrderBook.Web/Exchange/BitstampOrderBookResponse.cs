using System.Text.Json.Serialization;

namespace BsgOrderBook.Web.Exchange;

public sealed class BitstampOrderBookResponse
{
    [JsonPropertyName("timestamp")]
    public string? Timestamp { get; set; }

    [JsonPropertyName("bids")]
    public List<string[]>? Bids { get; set; }

    [JsonPropertyName("asks")]
    public List<string[]>? Asks { get; set; }
}
