import type { FeedConnectionState } from './use-order-book-feed'

type StatusPillProps = {
    status: FeedConnectionState
    lastUpdatedAt: Date | null
    isStale: boolean
}

const labels: Record<FeedConnectionState, string> = {
    loading: 'Connecting',
    live: 'Live',
    reconnecting: 'Reconnecting',
    offline: 'Offline',
    error: 'Unavailable',
}

const statusClasses: Record<FeedConnectionState, string> = {
    loading: 'text-slate-400',
    live: 'text-emerald-400',
    reconnecting: 'text-amber-400',
    offline: 'text-red-400',
    error: 'text-red-400',
}

export function StatusPill({ status, lastUpdatedAt, isStale }: StatusPillProps) {
    const time = lastUpdatedAt ? lastUpdatedAt.toLocaleTimeString() : null
    const isStaleLive = status === 'live' && isStale
    const label = isStaleLive ? 'Stale' : labels[status]
    const tone = isStaleLive ? 'text-amber-400' : statusClasses[status]

    return (
        <span className={`inline-flex items-center gap-2 text-sm font-medium tabular-nums ${tone}`}>
            <span className="h-2 w-2 rounded-full bg-current" />
            {label}
            {time ? ` · ${time}` : null}
        </span>
    )
}
