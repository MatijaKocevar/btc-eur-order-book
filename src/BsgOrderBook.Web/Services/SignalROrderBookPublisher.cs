using BsgOrderBook.Web.Contracts;
using BsgOrderBook.Web.Domain;
using BsgOrderBook.Web.Hubs;

using Microsoft.AspNetCore.SignalR;

namespace BsgOrderBook.Web.Services;

public sealed class SignalROrderBookPublisher(IHubContext<OrderBookHub> hub)
    : IOrderBookUpdatePublisher
{
    public Task PublishAsync(OrderBookSnapshot snapshot, CancellationToken cancellationToken) =>
        hub.Clients.All.SendAsync(
            "OrderBookUpdated",
            OrderBookResponseMapper.FromSnapshot(snapshot),
            cancellationToken);
}
