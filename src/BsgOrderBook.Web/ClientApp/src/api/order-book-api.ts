import { getJson } from './http'
import type { OrderBookSnapshot } from '../lib/order-book-types'

export function fetchOrderBook(signal?: AbortSignal): Promise<OrderBookSnapshot> {
  return getJson<OrderBookSnapshot>('/api/order-book', signal)
}
