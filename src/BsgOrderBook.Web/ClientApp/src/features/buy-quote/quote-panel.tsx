import { useState } from 'react'
import { useQuote } from './use-quote'
import { parseBtcAmount } from './parse-btc-amount'
import { QuoteSummary } from './quote-summary'

type QuotePanelProps = {
    snapshotAcquiredAtUtc: string | null
}

const presets = [0.1, 1, 5, 10]

const focusClass =
    'focus-visible:outline focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-400'

export function QuotePanel({ snapshotAcquiredAtUtc }: QuotePanelProps) {
    const [amountInput, setAmountInput] = useState('1')
    const amount = parseBtcAmount(amountInput)
    const { quote, isLoading, error } = useQuote(amount, snapshotAcquiredAtUtc ?? '')
    const isDisabled = snapshotAcquiredAtUtc === null

    return (
        <section className="min-w-0 rounded-2xl border border-slate-800 bg-slate-900 p-4">
            <h2 className="text-lg font-semibold">Buy quote</h2>
            <p className="mt-1 text-sm text-slate-400">Enter the amount of BTC you want to buy.</p>

            <div className="mt-4">
                <label
                    htmlFor="quote-amount"
                    className="text-xs uppercase tracking-wide text-slate-400"
                >
                    Amount in BTC
                </label>
                <input
                    id="quote-amount"
                    type="text"
                    inputMode="decimal"
                    autoComplete="off"
                    value={amountInput}
                    disabled={isDisabled}
                    onChange={(event) => setAmountInput(event.target.value)}
                    className={`mt-2 w-full rounded-lg border border-slate-700 bg-slate-950 px-3 py-2 text-lg text-slate-100 outline-none tabular-nums focus:border-sky-500 disabled:cursor-not-allowed disabled:opacity-50 ${focusClass}`}
                />
            </div>

            <div className="mt-3 flex flex-wrap gap-2">
                {presets.map((preset) => (
                    <button
                        key={preset}
                        type="button"
                        disabled={isDisabled}
                        onClick={() => setAmountInput(String(preset))}
                        className={`rounded-lg border border-slate-700 px-3 py-1 text-sm tabular-nums text-slate-200 hover:border-sky-500 hover:text-sky-300 disabled:cursor-not-allowed disabled:opacity-50 ${focusClass}`}
                    >
                        {preset} BTC
                    </button>
                ))}
            </div>

            <div aria-live="polite" className="mt-5 min-h-24">
                <p className="min-h-5 text-sm text-slate-400">
                    {isLoading && !quote ? 'Pricing...' : null}
                </p>
                {error && (
                    <p role="alert" className="text-sm text-amber-400">
                        {error}
                    </p>
                )}
                {!error && quote && <QuoteSummary quote={quote} />}
            </div>
        </section>
    )
}
