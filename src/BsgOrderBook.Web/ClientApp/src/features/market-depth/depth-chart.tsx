import {
    CategoryScale,
    Chart as ChartJS,
    Filler,
    Legend,
    LinearScale,
    LineElement,
    PointElement,
    Tooltip,
} from 'chart.js'
import { Line } from 'react-chartjs-2'
import { buildDepthSeries } from './depth-series'
import { formatBtc, formatEur, formatEurCompact } from '../../shared/lib/format'
import type { OrderBookSnapshot } from '../../shared/types/order-book'

ChartJS.register(CategoryScale, LinearScale, PointElement, LineElement, Filler, Tooltip, Legend)

type DepthChartProps = {
    snapshot: OrderBookSnapshot
}

export function DepthChart({ snapshot }: DepthChartProps) {
    const { bids, asks } = buildDepthSeries(snapshot)
    const points = [...bids, ...asks]
    const prices = points.map((point) => point.x)
    const minPrice = prices.length > 0 ? Math.min(...prices) : 0
    const maxPrice = prices.length > 0 ? Math.max(...prices) : 1
    const maxBtc = points.length > 0 ? Math.max(...points.map((point) => point.y)) : 1
    const midPrice =
        snapshot.bestBid !== null && snapshot.bestAsk !== null
            ? (snapshot.bestBid + snapshot.bestAsk) / 2
            : (minPrice + maxPrice) / 2
    const halfRange = Math.max(midPrice - minPrice, maxPrice - midPrice, 1)
    const xMin = midPrice - halfRange
    const xMax = midPrice + halfRange
    const bidSeries =
        bids.length > 0 && bids[0].x > xMin ? [{ x: xMin, y: bids[0].y }, ...bids] : bids
    const askSeries =
        asks.length > 0 && asks[asks.length - 1].x < xMax
            ? [...asks, { x: xMax, y: asks[asks.length - 1].y }]
            : asks
    const yStep = Math.max(1, Math.ceil(maxBtc / 6))
    const yMax = Math.max(yStep, Math.ceil(maxBtc / yStep) * yStep)

    return (
        <Line
            data={{
                datasets: [
                    {
                        label: 'Bids',
                        data: bidSeries,
                        borderColor: '#22c55e',
                        backgroundColor: 'rgba(34, 197, 94, 0.18)',
                        fill: 'origin',
                        stepped: 'middle',
                        pointRadius: 0,
                        borderWidth: 2,
                    },
                    {
                        label: 'Asks',
                        data: askSeries,
                        borderColor: '#ef4444',
                        backgroundColor: 'rgba(239, 68, 68, 0.18)',
                        fill: 'origin',
                        stepped: 'middle',
                        pointRadius: 0,
                        borderWidth: 2,
                    },
                    {
                        label: 'Mid',
                        data: [
                            { x: midPrice, y: 0 },
                            { x: midPrice, y: yMax },
                        ],
                        borderColor: 'rgba(148, 163, 184, 0.6)',
                        borderWidth: 1,
                        borderDash: [4, 4],
                        pointRadius: 0,
                        fill: false,
                    },
                ],
            }}
            options={{
                responsive: true,
                maintainAspectRatio: false,
                animation: false,
                interaction: { mode: 'nearest', intersect: false },
                scales: {
                    x: {
                        type: 'linear',
                        min: xMin,
                        max: xMax,
                        ticks: {
                            autoSkip: true,
                            maxTicksLimit: 6,
                            maxRotation: 0,
                            minRotation: 0,
                            callback: (value) => formatEurCompact(Number(value)),
                        },
                    },
                    y: {
                        beginAtZero: true,
                        max: yMax,
                        ticks: {
                            stepSize: yStep,
                            callback: (value) => formatBtc(Number(value)),
                        },
                    },
                },
                plugins: {
                    legend: {
                        position: 'top',
                        labels: { filter: (item) => item.text !== 'Mid' },
                    },
                    tooltip: {
                        filter: (item) => item.dataset.label !== 'Mid',
                        callbacks: {
                            label: (context) => {
                                const price = context.parsed.x ?? 0
                                const amount = context.parsed.y ?? 0

                                return `${context.dataset.label}: ${formatBtc(amount)} at ${formatEur(price)}`
                            },
                        },
                    },
                },
            }}
        />
    )
}
