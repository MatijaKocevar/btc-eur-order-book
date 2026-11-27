import { useEffect, useState } from 'react'
import { ApiError } from '../../shared/lib/http'
import { fetchQuote } from './quote-api'
import type { Quote } from './quote-types'

export type QuoteState = {
    quote: Quote | null
    isLoading: boolean
    error: string | null
}

type QuoteLoad = {
    amount: number
    quote: Quote | null
    error: string | null
}

function describeQuoteError(caughtError: unknown): string {
    if (caughtError instanceof ApiError && caughtError.status === 503) {
        return 'Waiting for market data.'
    }

    return 'Could not price this order. Retrying on the next update.'
}

export function useQuote(amount: number | null, refreshKey: string): QuoteState {
    const [load, setLoad] = useState<QuoteLoad | null>(null)
    const [isLoading, setIsLoading] = useState(false)

    useEffect(() => {
        if (amount === null) {
            return
        }

        const controller = new AbortController()

        const timeout = window.setTimeout(async () => {
            setIsLoading(true)

            try {
                const nextQuote = await fetchQuote(amount, controller.signal)

                if (!controller.signal.aborted) {
                    setLoad({ amount, quote: nextQuote, error: null })
                }
            } catch (caughtError: unknown) {
                if (!controller.signal.aborted) {
                    setLoad({ amount, quote: null, error: describeQuoteError(caughtError) })
                }
            } finally {
                if (!controller.signal.aborted) {
                    setIsLoading(false)
                }
            }
        }, 250)

        return () => {
            window.clearTimeout(timeout)
            controller.abort()
        }
    }, [amount, refreshKey])

    if (amount === null) {
        return { quote: null, isLoading: false, error: null }
    }

    const current = load !== null && load.amount === amount ? load : null

    return {
        quote: current?.quote ?? null,
        isLoading,
        error: current?.error ?? null,
    }
}
