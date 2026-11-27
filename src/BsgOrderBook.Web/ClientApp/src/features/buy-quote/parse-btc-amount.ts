export function parseBtcAmount(value: string): number | null {
    const normalized = value.trim().replace(',', '.')
    const amount = Number(normalized)

    return Number.isFinite(amount) && amount > 0 ? amount : null
}
