import { HubConnectionBuilder, LogLevel } from '@microsoft/signalr'
import { useEffect, useState } from 'react'
import { ApiError } from '../../shared/lib/http'
import { fetchOrderBook } from './order-book-api'
import type { OrderBookSnapshot } from '../../shared/types/order-book'

export type FeedConnectionState = 'loading' | 'live' | 'reconnecting' | 'offline' | 'error'

export type OrderBookFeed = {
    snapshot: OrderBookSnapshot | null
    status: FeedConnectionState
    lastUpdatedAt: Date | null
    error: string | null
}

const retryDelayMs = 5_000

function describeError(caughtError: unknown): string {
    return caughtError instanceof Error ? caughtError.message : 'Failed to connect'
}

function isWaitingForMarketData(caughtError: unknown): boolean {
    return caughtError instanceof ApiError && caughtError.status === 503
}

export function useOrderBookFeed(): OrderBookFeed {
    const [snapshot, setSnapshot] = useState<OrderBookSnapshot | null>(null)
    const [status, setStatus] = useState<FeedConnectionState>('loading')
    const [lastUpdatedAt, setLastUpdatedAt] = useState<Date | null>(null)
    const [error, setError] = useState<string | null>(null)

    useEffect(() => {
        const controller = new AbortController()
        let isActive = true
        let retryTimer: number | null = null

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

        const loadSnapshot = async () => {
            try {
                applySnapshot(await fetchOrderBook(controller.signal))
            } catch (caughtError: unknown) {
                if (!isActive || controller.signal.aborted) {
                    return
                }

                if (isWaitingForMarketData(caughtError)) {
                    setStatus('loading')
                    setError(null)
                    return
                }

                setStatus('error')
                setError(describeError(caughtError))
            }
        }

        const start = async () => {
            if (!isActive) {
                return
            }

            try {
                await connection.start()
            } catch {
                if (!isActive) {
                    return
                }

                setStatus('offline')
                setError('Connection to the order book hub failed')
                retryTimer = window.setTimeout(() => void start(), retryDelayMs)
                return
            }

            await loadSnapshot()
        }

        connection.on('OrderBookUpdated', applySnapshot)

        connection.onreconnecting(() => {
            if (isActive) {
                setStatus('reconnecting')
            }
        })

        connection.onreconnected(() => {
            if (isActive) {
                void loadSnapshot()
            }
        })

        connection.onclose(() => {
            if (isActive) {
                setStatus('offline')
            }
        })

        void start()

        return () => {
            isActive = false
            controller.abort()

            if (retryTimer !== null) {
                window.clearTimeout(retryTimer)
            }

            connection.off('OrderBookUpdated', applySnapshot)
            void connection.stop()
        }
    }, [])

    return { snapshot, status, lastUpdatedAt, error }
}
