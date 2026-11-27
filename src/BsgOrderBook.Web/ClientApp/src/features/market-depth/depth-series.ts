import type { OrderBookLevel, OrderBookSnapshot } from '../../shared/types/order-book'

export type DepthPoint = {
    x: number
    y: number
}

export type DepthSeries = {
    bids: DepthPoint[]
    asks: DepthPoint[]
}

export function buildDepthSeries(snapshot: OrderBookSnapshot, maxLevelsPerSide = 50): DepthSeries {
    return {
        bids: buildCumulativePoints(snapshot.bids.slice(0, maxLevelsPerSide)).reverse(),
        asks: buildCumulativePoints(snapshot.asks.slice(0, maxLevelsPerSide)),
    }
}

function buildCumulativePoints(levels: OrderBookLevel[]): DepthPoint[] {
    let total = 0

    return levels.map((level) => {
        total += level.amount

        return { x: level.price, y: total }
    })
}
