import { getJson, putJson } from '../../shared/lib/http'

export type PublishInterval = 1 | 3 | 10

export type PublishSettings = {
    publishIntervalSeconds: PublishInterval
}

export function fetchPublishSettings(signal?: AbortSignal): Promise<PublishSettings> {
    return getJson<PublishSettings>('/api/settings', signal)
}

export function updatePublishInterval(
    publishIntervalSeconds: PublishInterval,
    signal?: AbortSignal,
): Promise<PublishSettings> {
    return putJson<PublishSettings>('/api/settings', { publishIntervalSeconds }, signal)
}
