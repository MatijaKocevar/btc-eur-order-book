namespace BsgOrderBook.Web.Data;

public sealed class OrderBookSnapshotEntity
{
    public long Id { get; set; }
    public DateTime AcquiredAtUtc { get; set; }
    public long ExchangeTimestamp { get; set; }
    public string PayloadJson { get; set; } = string.Empty;
    public int BidCount { get; set; }
    public int AskCount { get; set; }
    public decimal? BestBid { get; set; }
    public decimal? BestAsk { get; set; }
}
