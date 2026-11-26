using BsgOrderBook.Web.Api.Contracts;
using BsgOrderBook.Web.Domain;

namespace BsgOrderBook.Web.Api;

public static class QuoteResponseMapper
{
    public static QuoteResponse FromResult(QuoteResult result) => new(
        result.RequestedBtc,
        result.FilledBtc,
        result.TotalEur,
        result.AveragePriceEur,
        result.WorstPriceEur,
        result.IsFullyFilled,
        result.SnapshotAcquiredAtUtc,
        result.Fills
            .Select(fill => new QuoteFillResponse(fill.PriceEur, fill.Btc, fill.Eur))
            .ToArray());
}
