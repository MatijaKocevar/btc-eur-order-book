const eurFormatter = new Intl.NumberFormat('en-IE', {
    style: 'currency',
    currency: 'EUR',
})

const eurCompactFormatter = new Intl.NumberFormat('en-IE', {
    style: 'currency',
    currency: 'EUR',
    maximumFractionDigits: 0,
})

const btcFormatter = new Intl.NumberFormat('en-IE', {
    minimumFractionDigits: 0,
    maximumFractionDigits: 8,
})

export function formatEur(value: number): string {
    return eurFormatter.format(value)
}

export function formatEurCompact(value: number): string {
    return eurCompactFormatter.format(value)
}

export function formatBtc(value: number): string {
    return `${btcFormatter.format(value)} BTC`
}
