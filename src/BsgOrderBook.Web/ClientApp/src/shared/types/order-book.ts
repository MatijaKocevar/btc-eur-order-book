export type OrderBookLevel = {
    price: number
    amount: number
}

export type OrderBookSnapshot = {
    acquiredAtUtc: string
    exchangeTimestamp: number
    bestBid: number | null
    bestAsk: number | null
    spread: number | null
    bids: OrderBookLevel[]
    asks: OrderBookLevel[]
}
