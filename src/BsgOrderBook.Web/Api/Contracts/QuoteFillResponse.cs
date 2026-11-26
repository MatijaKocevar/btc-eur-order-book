namespace BsgOrderBook.Web.Api.Contracts;

public sealed record QuoteFillResponse(decimal PriceEur, decimal Btc, decimal Eur);
