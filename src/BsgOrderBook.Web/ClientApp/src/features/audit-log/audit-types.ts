export type AuditSnapshotSummary = {
    id: number
    acquiredAtUtc: string
    exchangeTimestamp: number
    bidCount: number
    askCount: number
    bestBid: number | null
    bestAsk: number | null
}
