using System.Globalization;
using System.Text.Json;

using BsgOrderBook.Web.Domain;

namespace BsgOrderBook.Web.Exchange;

public static class BitstampOrderBookParser
{
    private const int LevelValueCount = 2;
    private const int PayloadPrefixLength = 80;

    public static OrderBookSnapshot Parse(string json, DateTimeOffset acquiredAtUtc)
    {
        string payloadPrefix = CreatePayloadPrefix(json);
        BitstampOrderBookResponse? response = JsonSerializer.Deserialize<BitstampOrderBookResponse>(json);

        if (response is null)
        {
            throw new FormatException($"Bitstamp payload could not be deserialized. Payload: {payloadPrefix}");
        }

        return Parse(response, acquiredAtUtc, payloadPrefix);
    }

    public static OrderBookSnapshot Parse(
        BitstampOrderBookResponse response,
        DateTimeOffset acquiredAtUtc,
        string payloadPrefix)
    {
        if (response.Bids is null)
        {
            throw new FormatException($"Bitstamp payload is missing bids. Payload: {payloadPrefix}");
        }

        if (response.Asks is null)
        {
            throw new FormatException($"Bitstamp payload is missing asks. Payload: {payloadPrefix}");
        }

        List<OrderBookLevel> bids = ParseLevels(response.Bids, "bids", payloadPrefix);
        List<OrderBookLevel> asks = ParseLevels(response.Asks, "asks", payloadPrefix);

        bids.Sort((left, right) => right.Price.CompareTo(left.Price));
        asks.Sort((left, right) => left.Price.CompareTo(right.Price));

        return new OrderBookSnapshot(
            acquiredAtUtc,
            ParseTimestamp(response.Timestamp),
            bids,
            asks);
    }

    private static List<OrderBookLevel> ParseLevels(
        List<string[]> levels,
        string side,
        string payloadPrefix)
    {
        List<OrderBookLevel> parsedLevels = new(levels.Count);

        foreach (string[] level in levels)
        {
            parsedLevels.Add(ParseLevel(level, side, payloadPrefix));
        }

        return parsedLevels;
    }

    private static OrderBookLevel ParseLevel(string[] level, string side, string payloadPrefix)
    {
        if (level.Length < LevelValueCount)
        {
            throw new FormatException(
                $"Bitstamp {side} level must contain a price and an amount. Payload: {payloadPrefix}");
        }

        decimal price = ParsePositiveDecimal(level[0], side, "price", payloadPrefix);
        decimal amount = ParsePositiveDecimal(level[1], side, "amount", payloadPrefix);

        return new OrderBookLevel(price, amount);
    }

    private static decimal ParsePositiveDecimal(
        string value,
        string side,
        string fieldName,
        string payloadPrefix)
    {
        bool isParsed = decimal.TryParse(
            value,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out decimal parsedValue);

        if (!isParsed || parsedValue <= 0)
        {
            throw new FormatException(
                $"Bitstamp {side} level has an invalid {fieldName} '{value}'. Payload: {payloadPrefix}");
        }

        return parsedValue;
    }

    private static long ParseTimestamp(string? timestamp) =>
        long.TryParse(timestamp, NumberStyles.Integer, CultureInfo.InvariantCulture, out long parsedTimestamp)
            ? parsedTimestamp
            : 0;

    private static string CreatePayloadPrefix(string json) =>
        json.Length <= PayloadPrefixLength ? json : json[..PayloadPrefixLength];
}
