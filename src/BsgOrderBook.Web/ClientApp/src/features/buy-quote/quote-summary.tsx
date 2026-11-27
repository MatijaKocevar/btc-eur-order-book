import { formatBtc, formatEur } from '../../shared/lib/format'
import type { Quote } from './quote-types'

type QuoteSummaryProps = {
    quote: Quote
}

export function QuoteSummary({ quote }: QuoteSummaryProps) {
    if (quote.filledBtc === 0) {
        return <p className="text-sm text-amber-400">No asks available.</p>
    }

    const rows = [
        { label: 'Average', value: `${formatEur(quote.averagePriceEur)} per BTC` },
        ...(quote.worstPriceEur !== null
            ? [{ label: 'Worst level', value: formatEur(quote.worstPriceEur) }]
            : []),
        {
            label: 'Filled',
            value: `${formatBtc(quote.filledBtc)} of ${formatBtc(quote.requestedBtc)}`,
        },
    ]

    return (
        <div className="space-y-4">
            <div className="rounded-xl border border-slate-800 bg-slate-950 p-4">
                <p className="text-xs uppercase tracking-wide text-slate-400">Total</p>
                <p className="mt-1 text-3xl font-semibold tabular-nums text-emerald-400">
                    {formatEur(quote.totalEur)}
                </p>
            </div>

            <dl className="space-y-2">
                {rows.map((row) => (
                    <div
                        key={row.label}
                        className="flex items-baseline justify-between gap-3 text-sm"
                    >
                        <dt className="text-slate-400">{row.label}</dt>
                        <dd className="text-right tabular-nums text-slate-100">{row.value}</dd>
                    </div>
                ))}
            </dl>

            {!quote.isFullyFilled && (
                <p className="rounded-lg border border-amber-500/40 bg-amber-500/10 px-3 py-2 text-sm text-amber-300">
                    Only {formatBtc(quote.filledBtc)} available at these prices. Total is for the
                    filled amount.
                </p>
            )}
        </div>
    )
}
