using System.Text.Json.Serialization;

namespace BsgOrderBook.Web.Exchange;

public sealed class BitstampWebSocketMessage
{
    [JsonPropertyName("event")]
    public string? Event { get; set; }

    [JsonPropertyName("channel")]
    public string? Channel { get; set; }

    [JsonPropertyName("data")]
    public BitstampOrderBookResponse? Data { get; set; }
}
