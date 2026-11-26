using BsgOrderBook.Web.Domain;

namespace BsgOrderBook.Web.Services;

public interface IOrderBookUpdatePublisher
{
    Task PublishAsync(OrderBookSnapshot snapshot, CancellationToken cancellationToken);
}
