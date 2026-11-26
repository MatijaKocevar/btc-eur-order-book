using BsgOrderBook.Web.Domain;

namespace BsgOrderBook.Web.Services;

public sealed class OrderBookCache
{
    private OrderBookSnapshot? _current;

    public OrderBookSnapshot? Current => Volatile.Read(ref _current);

    public void Replace(OrderBookSnapshot snapshot) => Volatile.Write(ref _current, snapshot);
}
