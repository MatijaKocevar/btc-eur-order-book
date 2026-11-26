import { getJson } from './http'
import type { Quote } from '../lib/quote-types'

export function fetchQuote(amount: number, signal?: AbortSignal): Promise<Quote> {
  const query = new URLSearchParams({ amount: String(amount) })

  return getJson<Quote>(`/api/quote?${query}`, signal)
}
