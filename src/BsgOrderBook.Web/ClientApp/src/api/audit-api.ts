import { getJson } from './http'
import type { AuditSnapshotSummary } from '../lib/audit-types'

export function fetchAuditSnapshots(
  limit = 20,
  signal?: AbortSignal,
): Promise<AuditSnapshotSummary[]> {
  const query = new URLSearchParams({ limit: String(limit) })

  return getJson<AuditSnapshotSummary[]>(`/api/audit/snapshots?${query}`, signal)
}
