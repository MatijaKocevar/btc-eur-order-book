import { describe, expect, it } from 'vitest'
import { parseBtcAmount } from './parse-btc-amount'

describe('parseBtcAmount', () => {
    it('parseBtcAmount_Integer_ReturnsNumber', () => {
        expect(parseBtcAmount('10')).toBe(10)
    })

    it('parseBtcAmount_CommaDecimal_ReturnsNumber', () => {
        expect(parseBtcAmount('0,5')).toBe(0.5)
    })

    it('parseBtcAmount_Empty_ReturnsNull', () => {
        expect(parseBtcAmount('')).toBeNull()
    })

    it('parseBtcAmount_Zero_ReturnsNull', () => {
        expect(parseBtcAmount('0')).toBeNull()
    })

    it('parseBtcAmount_Text_ReturnsNull', () => {
        expect(parseBtcAmount('abc')).toBeNull()
    })
})
