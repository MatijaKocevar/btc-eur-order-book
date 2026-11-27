import { getJson } from '../../shared/lib/http'
import type { OrderBookSnapshot } from '../../shared/types/order-book'

export function fetchOrderBook(signal?: AbortSignal): Promise<OrderBookSnapshot> {
    return getJson<OrderBookSnapshot>('/api/order-book', signal)
}
