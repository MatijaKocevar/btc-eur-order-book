import { AuditTable } from '../features/audit-log'
import { DepthChart } from '../features/market-depth'
import { FeedStatus } from '../features/order-book-feed'
import { PublishIntervalSelect } from '../features/publish-settings'
import { QuotePanel } from '../features/buy-quote'
import { useOrderBookFeed } from '../features/order-book-feed'

export function App() {
    const { snapshot, status, lastUpdatedAt, error } = useOrderBookFeed()

    return (
        <main className="min-h-screen bg-slate-950 px-4 py-8 text-slate-100 sm:px-6 sm:py-10">
            <header className="mx-auto flex max-w-6xl flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
                <div>
                    <p className="text-xs uppercase tracking-[0.3em] text-sky-400">
                        Bitstamp · BTC/EUR
                    </p>
                    <h1 className="mt-2 text-3xl font-semibold">Market depth</h1>
                </div>
                <div className="flex flex-wrap items-start gap-4">
                    <PublishIntervalSelect />
                    <FeedStatus
                        status={status}
                        lastUpdatedAt={lastUpdatedAt}
                        snapshotAcquiredAtUtc={snapshot?.acquiredAtUtc ?? null}
                    />
                </div>
            </header>

            <div className="mx-auto mt-8 grid max-w-6xl gap-6 lg:grid-cols-[minmax(0,2fr)_minmax(280px,1fr)]">
                <section className="flex h-[360px] min-w-0 flex-col rounded-2xl border border-slate-800 bg-slate-900 p-4 sm:h-[520px]">
                    {status === 'error' && !snapshot && <p className="text-red-400">{error}</p>}
                    {!snapshot && status !== 'error' && (
                        <p className="text-slate-400">Loading order book...</p>
                    )}
                    {snapshot && (
                        <div className="min-h-0 flex-1">
                            <DepthChart snapshot={snapshot} />
                        </div>
                    )}
                </section>

                <QuotePanel snapshotAcquiredAtUtc={snapshot?.acquiredAtUtc ?? null} />
            </div>

            <AuditTable />
        </main>
    )
}
