import { useEffect, useState } from 'react'
import { fetchQuote } from '../api/quote-api'
import type { Quote } from '../lib/quote-types'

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
          const message =
            caughtError instanceof Error ? caughtError.message : 'Could not price this order'

          setLoad({ amount, quote: null, error: message })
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
