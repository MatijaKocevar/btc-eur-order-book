import { useNow } from '../../shared/hooks/use-now'
import type { FeedConnectionState } from './use-order-book-feed'
import { isStale } from '../../shared/lib/time'
import { StatusPill } from './status-pill'

type FeedStatusProps = {
    status: FeedConnectionState
    lastUpdatedAt: Date | null
    snapshotAcquiredAtUtc: string | null
}

export function FeedStatus({ status, lastUpdatedAt, snapshotAcquiredAtUtc }: FeedStatusProps) {
    const now = useNow()
    const stale = snapshotAcquiredAtUtc ? isStale(snapshotAcquiredAtUtc, now) : false

    return (
        <div className="flex flex-wrap items-center gap-3">
            <StatusPill status={status} lastUpdatedAt={lastUpdatedAt} isStale={stale} />
            {stale ? (
                <p className="text-xs text-amber-400">
                    The last update is more than 15 seconds old. The exchange feed may be down.
                </p>
            ) : null}
        </div>
    )
}
