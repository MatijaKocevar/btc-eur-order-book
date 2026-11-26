import { useAuditLog } from '../hooks/use-audit-log'
import { formatEur } from '../lib/format'

function formatBestPrice(value: number | null): string {
  return value === null ? '—' : formatEur(value)
}

function formatAcquiredAt(acquiredAtUtc: string): string {
  return new Date(acquiredAtUtc).toLocaleString()
}

export function AuditTable() {
  const { snapshots, isLoading, error, refresh } = useAuditLog()

  return (
    <section className="mx-auto mt-6 max-w-6xl rounded-2xl border border-slate-800 bg-slate-900 p-4">
      <div className="flex items-start justify-between gap-4">
        <div>
          <h2 className="text-lg font-semibold">Recent snapshots</h2>
          <p className="mt-1 text-sm text-slate-400">
            Every order book shown in the demo is stored in the audit log.
          </p>
        </div>
        <button
          type="button"
          onClick={refresh}
          className="rounded-lg border border-slate-700 px-3 py-1 text-sm text-slate-200 hover:border-sky-500 hover:text-sky-300 focus-visible:outline focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-400"
        >
          Refresh
        </button>
      </div>

      {error && (
        <p role="alert" className="mt-4 text-sm text-red-400">
          {error}
        </p>
      )}

      {isLoading && <p className="mt-4 text-sm text-slate-400">Loading audit log...</p>}

      {!isLoading && snapshots.length === 0 && !error && (
        <p className="mt-4 text-sm text-slate-400">No snapshots yet.</p>
      )}

      {snapshots.length > 0 && (
        <div className="mt-4 overflow-x-auto">
          <table
            aria-label="Recent snapshots"
            className="w-full min-w-[560px] text-left text-sm tabular-nums"
          >
            <thead>
              <tr className="border-b border-slate-800 text-xs uppercase tracking-wide text-slate-400">
                <th scope="col" className="px-3 py-2 font-medium">
                  Acquired
                </th>
                <th scope="col" className="px-3 py-2 text-right font-medium">
                  Bids
                </th>
                <th scope="col" className="px-3 py-2 text-right font-medium">
                  Asks
                </th>
                <th scope="col" className="px-3 py-2 text-right font-medium">
                  Best bid
                </th>
                <th scope="col" className="px-3 py-2 text-right font-medium">
                  Best ask
                </th>
              </tr>
            </thead>
            <tbody>
              {snapshots.map((snapshot) => (
                <tr key={snapshot.id} className="border-b border-slate-800/70 last:border-0">
                  <td className="px-3 py-2 text-slate-300">
                    {formatAcquiredAt(snapshot.acquiredAtUtc)}
                  </td>
                  <td className="px-3 py-2 text-right text-slate-100">{snapshot.bidCount}</td>
                  <td className="px-3 py-2 text-right text-slate-100">{snapshot.askCount}</td>
                  <td className="px-3 py-2 text-right text-emerald-400">
                    {formatBestPrice(snapshot.bestBid)}
                  </td>
                  <td className="px-3 py-2 text-right text-red-400">
                    {formatBestPrice(snapshot.bestAsk)}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </section>
  )
}
