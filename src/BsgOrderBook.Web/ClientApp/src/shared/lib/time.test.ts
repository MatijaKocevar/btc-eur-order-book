import { describe, expect, it } from 'vitest'
import { isStale } from './time'

const now = Date.parse('2026-01-01T12:00:00.000Z')

describe('isStale', () => {
    it('isStale_FreshSnapshot_ReturnsFalse', () => {
        expect(isStale('2026-01-01T11:59:50.000Z', now)).toBe(false)
    })

    it('isStale_OldSnapshot_ReturnsTrue', () => {
        expect(isStale('2026-01-01T11:59:44.000Z', now)).toBe(true)
    })

    it('isStale_ExactlyAtThreshold_ReturnsFalse', () => {
        expect(isStale('2026-01-01T11:59:45.000Z', now)).toBe(false)
    })

    it('isStale_InvalidTimestamp_ReturnsTrue', () => {
        expect(isStale('not-a-timestamp', now)).toBe(true)
    })
})
