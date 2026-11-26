using BsgOrderBook.Web.Domain;

namespace BsgOrderBook.Web.Services;

public static class QuoteCalculator
{
    public static QuoteResult Calculate(OrderBookSnapshot snapshot, decimal requestedBtc)
    {
        if (requestedBtc <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(requestedBtc),
                "BTC amount must be greater than zero.");
        }

        var remainingBtc = requestedBtc;
        var totalEur = 0m;
        var fills = new List<QuoteFill>();

        foreach (var ask in snapshot.Asks)
        {
            if (remainingBtc == 0)
            {
                break;
            }

            var filledBtc = Math.Min(remainingBtc, ask.Amount);
            var filledEur = filledBtc * ask.Price;

            fills.Add(new QuoteFill(ask.Price, filledBtc, filledEur));

            remainingBtc -= filledBtc;
            totalEur += filledEur;
        }

        var totalFilledBtc = requestedBtc - remainingBtc;

        return new QuoteResult(
            requestedBtc,
            totalFilledBtc,
            totalEur,
            totalFilledBtc == 0 ? 0 : totalEur / totalFilledBtc,
            fills.Count == 0 ? null : fills[^1].PriceEur,
            remainingBtc == 0,
            snapshot.AcquiredAtUtc,
            fills);
    }
}
