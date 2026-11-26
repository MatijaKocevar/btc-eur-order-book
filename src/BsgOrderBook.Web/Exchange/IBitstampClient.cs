namespace BsgOrderBook.Web.Exchange;

public interface IBitstampClient
{
    Task<string> GetRawOrderBookAsync(CancellationToken cancellationToken);
}
