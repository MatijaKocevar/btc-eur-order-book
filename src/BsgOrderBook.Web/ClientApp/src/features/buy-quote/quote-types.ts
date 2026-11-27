export type QuoteFill = {
    priceEur: number
    btc: number
    eur: number
}

export type Quote = {
    requestedBtc: number
    filledBtc: number
    totalEur: number
    averagePriceEur: number
    worstPriceEur: number | null
    isFullyFilled: boolean
    snapshotAcquiredAtUtc: string
    fills: QuoteFill[]
}
