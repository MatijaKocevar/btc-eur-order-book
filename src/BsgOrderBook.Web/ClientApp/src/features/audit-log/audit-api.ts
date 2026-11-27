import { getJson } from '../../shared/lib/http'
import type { AuditSnapshotSummary } from './audit-types'

export function fetchAuditSnapshots(
    limit = 20,
    signal?: AbortSignal,
): Promise<AuditSnapshotSummary[]> {
    const query = new URLSearchParams({ limit: String(limit) })

    return getJson<AuditSnapshotSummary[]>(`/api/audit/snapshots?${query}`, signal)
}
