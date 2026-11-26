import { useEffect, useState } from 'react'
import { fetchOrderBook } from '../api/order-book-api'
import type { OrderBookSnapshot } from '../lib/order-book-types'

export type FeedStatus = 'loading' | 'ready' | 'error'

export type OrderBookFeed = {
  snapshot: OrderBookSnapshot | null
  status: FeedStatus
  error: string | null
}

export function useOrderBookFeed(): OrderBookFeed {
  const [snapshot, setSnapshot] = useState<OrderBookSnapshot | null>(null)
  const [status, setStatus] = useState<FeedStatus>('loading')
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    const controller = new AbortController()

    fetchOrderBook(controller.signal)
      .then((nextSnapshot) => {
        setSnapshot(nextSnapshot)
        setStatus('ready')
        setError(null)
      })
      .catch((caughtError: unknown) => {
        if (controller.signal.aborted) {
          return
        }

        setStatus('error')
        setError(caughtError instanceof Error ? caughtError.message : 'Failed to load order book')
      })

    return () => controller.abort()
  }, [])

  return { snapshot, status, error }
}
