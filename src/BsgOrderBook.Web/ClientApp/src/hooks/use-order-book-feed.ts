import { HubConnectionBuilder, LogLevel } from '@microsoft/signalr'
import { useEffect, useState } from 'react'
import { fetchOrderBook } from '../api/order-book-api'
import type { OrderBookSnapshot } from '../lib/order-book-types'

export type FeedStatus = 'loading' | 'live' | 'reconnecting' | 'offline' | 'error'

export type OrderBookFeed = {
  snapshot: OrderBookSnapshot | null
  status: FeedStatus
  lastUpdatedAt: Date | null
  error: string | null
}

export function useOrderBookFeed(): OrderBookFeed {
  const [snapshot, setSnapshot] = useState<OrderBookSnapshot | null>(null)
  const [status, setStatus] = useState<FeedStatus>('loading')
  const [lastUpdatedAt, setLastUpdatedAt] = useState<Date | null>(null)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    const controller = new AbortController()
    let isActive = true

    const connection = new HubConnectionBuilder()
      .withUrl('/hubs/order-book')
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Warning)
      .build()

    const applySnapshot = (nextSnapshot: OrderBookSnapshot) => {
      if (!isActive) {
        return
      }

      setSnapshot(nextSnapshot)
      setStatus('live')
      setError(null)
      setLastUpdatedAt(new Date())
    }

    connection.on('OrderBookUpdated', applySnapshot)

    connection.onreconnecting(() => {
      if (isActive) {
        setStatus('reconnecting')
      }
    })

    connection.onreconnected(async () => {
      if (!isActive) {
        return
      }

      try {
        applySnapshot(await fetchOrderBook(controller.signal))
      } catch {
        if (isActive) {
          setStatus('offline')
        }
      }
    })

    connection.onclose(() => {
      if (isActive) {
        setStatus('offline')
      }
    })

    const start = async () => {
      try {
        await connection.start()
        applySnapshot(await fetchOrderBook(controller.signal))
      } catch (caughtError: unknown) {
        if (!isActive) {
          return
        }

        setStatus('error')
        setError(caughtError instanceof Error ? caughtError.message : 'Failed to connect')
      }
    }

    void start()

    return () => {
      isActive = false
      controller.abort()
      connection.off('OrderBookUpdated', applySnapshot)
      void connection.stop()
    }
  }, [])

  return { snapshot, status, lastUpdatedAt, error }
}
