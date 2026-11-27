import { getJson } from '../../shared/lib/http'
import type { Quote } from './quote-types'

export function fetchQuote(amount: number, signal?: AbortSignal): Promise<Quote> {
    const query = new URLSearchParams({ amount: String(amount) })

    return getJson<Quote>(`/api/quote?${query}`, signal)
}
