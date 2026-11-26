import { AuditTable } from './components/audit-table'
import { DepthChart } from './components/depth-chart'
import { QuotePanel } from './components/quote-panel'
import { StatusPill } from './components/status-pill'
import { useOrderBookFeed } from './hooks/use-order-book-feed'

export function App() {
  const { snapshot, status, lastUpdatedAt, error } = useOrderBookFeed()

  return (
    <main className="min-h-screen bg-slate-950 px-6 py-10 text-slate-100">
      <header className="mx-auto flex max-w-6xl items-start justify-between gap-4">
        <div>
          <p className="text-xs uppercase tracking-[0.3em] text-sky-400">Bitstamp · BTC/EUR</p>
          <h1 className="mt-2 text-3xl font-semibold">Market depth</h1>
        </div>
        <StatusPill status={status} lastUpdatedAt={lastUpdatedAt} />
      </header>

      <div className="mx-auto mt-8 grid max-w-6xl gap-6 lg:grid-cols-[minmax(0,2fr)_minmax(280px,1fr)]">
        <section className="h-[520px] rounded-2xl border border-slate-800 bg-slate-900 p-4">
          {status === 'error' && <p className="text-red-400">{error}</p>}
          {!snapshot && status !== 'error' && (
            <p className="text-slate-400">Loading order book...</p>
          )}
          {snapshot && <DepthChart snapshot={snapshot} />}
        </section>

        <QuotePanel snapshotAcquiredAtUtc={snapshot?.acquiredAtUtc ?? null} />
      </div>

      <AuditTable />
    </main>
  )
}
