import { describe, expect, it } from 'vitest'
import { formatBtc, formatEur, formatEurCompact } from './format'

describe('formatEur', () => {
    it('includes the amount with cents', () => {
        expect(formatEur(30900)).toContain('30,900')
    })
})

describe('formatEurCompact', () => {
    it('omits cents for axis labels', () => {
        expect(formatEurCompact(55100)).toContain('55,100')
        expect(formatEurCompact(55100)).not.toContain('.')
    })
})

describe('formatBtc', () => {
    it('renders the full amount with the BTC suffix', () => {
        expect(formatBtc(0.12345678)).toBe('0.12345678 BTC')
    })

    it('does not add trailing zeros beyond the provided value', () => {
        expect(formatBtc(0.1234567)).toBe('0.1234567 BTC')
    })
})
