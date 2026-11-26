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
import type { Plugin } from 'chart.js'
import { Line } from 'react-chartjs-2'
import { buildDepthSeries } from '../lib/depth-series'
import { formatBtc, formatEur, formatEurCompact } from '../lib/format'
import type { OrderBookSnapshot } from '../lib/order-book-types'

ChartJS.register(CategoryScale, LinearScale, PointElement, LineElement, Filler, Tooltip, Legend)

type DepthChartProps = {
  snapshot: OrderBookSnapshot
}

function createMidPriceLine(price: number): Plugin<'line'> {
  return {
    id: 'mid-price-line',
    afterDraw(chart) {
      const x = chart.scales.x.getPixelForValue(price)
      const { top, bottom } = chart.chartArea
      const context = chart.ctx

      context.save()
      context.beginPath()
      context.setLineDash([4, 4])
      context.moveTo(x, top)
      context.lineTo(x, bottom)
      context.lineWidth = 1
      context.strokeStyle = 'rgba(148, 163, 184, 0.6)'
      context.stroke()
      context.restore()
    },
  }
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
  const halfRange = Math.max(500, Math.round((midPrice * 0.01) / 500) * 500)
  const xMin = Math.floor((midPrice - halfRange) / 500) * 500
  const xMax = xMin + halfRange * 2
  const yStep = Math.max(1, Math.ceil(maxBtc / 6))
  const yMax = Math.max(yStep, Math.ceil(maxBtc / yStep) * yStep)

  return (
    <Line
      plugins={[createMidPriceLine(midPrice)]}
      data={{
        datasets: [
          {
            label: 'Bids',
            data: bids,
            borderColor: '#22c55e',
            backgroundColor: 'rgba(34, 197, 94, 0.18)',
            fill: 'origin',
            stepped: 'middle',
            pointRadius: 0,
            borderWidth: 2,
          },
          {
            label: 'Asks',
            data: asks,
            borderColor: '#ef4444',
            backgroundColor: 'rgba(239, 68, 68, 0.18)',
            fill: 'origin',
            stepped: 'middle',
            pointRadius: 0,
            borderWidth: 2,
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
