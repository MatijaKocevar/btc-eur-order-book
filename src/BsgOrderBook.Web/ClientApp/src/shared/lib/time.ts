export function isStale(acquiredAtUtc: string, now: number, thresholdMs = 15_000): boolean {
    const acquiredAt = Date.parse(acquiredAtUtc)

    return Number.isNaN(acquiredAt) || now - acquiredAt > thresholdMs
}
