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
import { buildDepthSeries } from '../lib/depth-series'
import { formatBtc, formatEur } from '../lib/format'
import type { OrderBookSnapshot } from '../lib/order-book-types'

ChartJS.register(CategoryScale, LinearScale, PointElement, LineElement, Filler, Tooltip, Legend)

type DepthChartProps = {
  snapshot: OrderBookSnapshot
}

export function DepthChart({ snapshot }: DepthChartProps) {
  const { bids, asks } = buildDepthSeries(snapshot)

  return (
    <Line
      data={{
        datasets: [
          {
            label: 'Bids',
            data: bids,
            borderColor: '#22c55e',
            backgroundColor: 'rgba(34, 197, 94, 0.18)',
            fill: 'origin',
            stepped: true,
            pointRadius: 0,
            borderWidth: 2,
          },
          {
            label: 'Asks',
            data: asks,
            borderColor: '#ef4444',
            backgroundColor: 'rgba(239, 68, 68, 0.18)',
            fill: 'origin',
            stepped: true,
            pointRadius: 0,
            borderWidth: 2,
          },
        ],
      }}
      options={{
        responsive: true,
        maintainAspectRatio: false,
        interaction: { mode: 'nearest', intersect: false },
        scales: {
          x: {
            type: 'linear',
            ticks: { callback: (value) => formatEur(Number(value)) },
          },
          y: {
            beginAtZero: true,
            ticks: { callback: (value) => formatBtc(Number(value)) },
          },
        },
        plugins: {
          legend: { position: 'top' },
          tooltip: {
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
