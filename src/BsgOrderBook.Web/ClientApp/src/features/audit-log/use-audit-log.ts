import { useCallback, useEffect, useState } from 'react'
import { fetchAuditSnapshots } from './audit-api'
import type { AuditSnapshotSummary } from './audit-types'

export function useAuditLog(limit = 20, intervalMs = 15_000) {
    const [snapshots, setSnapshots] = useState<AuditSnapshotSummary[]>([])
    const [isLoading, setIsLoading] = useState(true)
    const [error, setError] = useState<string | null>(null)
    const [refreshToken, setRefreshToken] = useState(0)

    const refresh = useCallback(() => setRefreshToken((token) => token + 1), [])

    useEffect(() => {
        const controller = new AbortController()
        let isRequesting = false
        let isActive = true

        const load = async () => {
            if (isRequesting) {
                return
            }

            isRequesting = true

            try {
                const nextSnapshots = await fetchAuditSnapshots(limit, controller.signal)

                if (isActive) {
                    setSnapshots(nextSnapshots)
                    setError(null)
                }
            } catch (caughtError: unknown) {
                if (isActive && !controller.signal.aborted) {
                    setError(
                        caughtError instanceof Error
                            ? caughtError.message
                            : 'Could not load audit log',
                    )
                }
            } finally {
                isRequesting = false

                if (isActive) {
                    setIsLoading(false)
                }
            }
        }

        void load()
        const interval = window.setInterval(() => void load(), intervalMs)

        return () => {
            isActive = false
            controller.abort()
            window.clearInterval(interval)
        }
    }, [limit, intervalMs, refreshToken])

    return { snapshots, isLoading, error, refresh }
}
