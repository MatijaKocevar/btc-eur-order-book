import { describe, expect, it } from 'vitest'
import { buildDepthSeries } from './depth-series'
import type { OrderBookLevel, OrderBookSnapshot } from '../../shared/types/order-book'

const bids: OrderBookLevel[] = [
    { price: 100, amount: 1 },
    { price: 99, amount: 2 },
    { price: 98, amount: 3 },
]

const asks: OrderBookLevel[] = [
    { price: 101, amount: 1.5 },
    { price: 102, amount: 0.5 },
    { price: 103, amount: 2 },
]

function buildSnapshot(
    snapshotBids: OrderBookLevel[],
    snapshotAsks: OrderBookLevel[],
): OrderBookSnapshot {
    return {
        acquiredAtUtc: '2026-01-01T00:00:00Z',
        exchangeTimestamp: 1767225600,
        bestBid: snapshotBids[0]?.price ?? null,
        bestAsk: snapshotAsks[0]?.price ?? null,
        spread: null,
        bids: snapshotBids,
        asks: snapshotAsks,
    }
}

describe('buildDepthSeries', () => {
    it('buildDepthSeries_ReturnsBidsInAscendingPriceOrder', () => {
        const series = buildDepthSeries(buildSnapshot(bids, asks))

        expect(series.bids.map((point) => point.x)).toEqual([98, 99, 100])
    })

    it('buildDepthSeries_AccumulatesAmountsFromBestPriceOutward', () => {
        const series = buildDepthSeries(buildSnapshot(bids, asks))

        expect(series.bids.map((point) => point.y)).toEqual([6, 3, 1])
        expect(series.asks.map((point) => point.y)).toEqual([1.5, 2, 4])
    })

    it('buildDepthSeries_LimitsEachSideToMaxLevels', () => {
        const series = buildDepthSeries(buildSnapshot(bids, asks), 2)

        expect(series.bids).toEqual([
            { x: 99, y: 3 },
            { x: 100, y: 1 },
        ])
        expect(series.asks).toEqual([
            { x: 101, y: 1.5 },
            { x: 102, y: 2 },
        ])
    })

    it('buildDepthSeries_EmptyBook_ReturnsEmptySeries', () => {
        const series = buildDepthSeries(buildSnapshot([], []))

        expect(series.bids).toEqual([])
        expect(series.asks).toEqual([])
    })

    it('buildDepthSeries_DoesNotMutateSnapshot', () => {
        const snapshot = buildSnapshot(bids, asks)
        const originalBids = structuredClone(snapshot.bids)
        const originalAsks = structuredClone(snapshot.asks)

        buildDepthSeries(snapshot)

        expect(snapshot.bids).toEqual(originalBids)
        expect(snapshot.asks).toEqual(originalAsks)
    })
})
