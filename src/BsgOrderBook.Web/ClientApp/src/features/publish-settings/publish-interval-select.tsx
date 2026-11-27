import type { PublishInterval } from './settings-api'
import { usePublishSettings } from './use-publish-settings'

const options: Array<{ value: PublishInterval; label: string }> = [
    { value: 1, label: 'Realtime (1s)' },
    { value: 3, label: '3s' },
    { value: 10, label: '10s' },
]

export function PublishIntervalSelect() {
    const { interval, isSaving, error, update } = usePublishSettings()

    return (
        <div className="flex flex-col gap-1">
            <label
                htmlFor="publish-interval"
                className="text-[11px] uppercase tracking-wide text-slate-500"
            >
                Update rate
            </label>
            <select
                id="publish-interval"
                value={interval}
                disabled={isSaving}
                onChange={(event) => void update(Number(event.target.value) as PublishInterval)}
                className="rounded-lg border border-slate-700 bg-slate-900 px-2.5 py-1.5 text-sm text-slate-200 outline-none focus:border-sky-500 focus-visible:outline focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-sky-400 disabled:cursor-wait disabled:opacity-60"
            >
                {options.map((option) => (
                    <option key={option.value} value={option.value}>
                        {option.label}
                    </option>
                ))}
            </select>
            {error ? <p className="max-w-44 text-xs text-amber-400">{error}</p> : null}
        </div>
    )
}
