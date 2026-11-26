import type { FeedStatus } from '../hooks/use-order-book-feed'

type StatusPillProps = {
  status: FeedStatus
  lastUpdatedAt: Date | null
}

const labels: Record<FeedStatus, string> = {
  loading: 'Connecting',
  live: 'Live',
  reconnecting: 'Reconnecting',
  offline: 'Offline',
  error: 'Unavailable',
}

const statusClasses: Record<FeedStatus, string> = {
  loading: 'text-slate-400',
  live: 'text-emerald-400',
  reconnecting: 'text-amber-400',
  offline: 'text-red-400',
  error: 'text-red-400',
}

export function StatusPill({ status, lastUpdatedAt }: StatusPillProps) {
  const time = lastUpdatedAt ? lastUpdatedAt.toLocaleTimeString() : null

  return (
    <span className={`inline-flex items-center gap-2 text-sm font-medium ${statusClasses[status]}`}>
      <span className="h-2 w-2 rounded-full bg-current" />
      {labels[status]}
      {time ? ` · ${time}` : null}
    </span>
  )
}
