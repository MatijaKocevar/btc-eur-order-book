import { useEffect, useState } from 'react'
import { fetchPublishSettings, updatePublishInterval, type PublishInterval } from './settings-api'

export function usePublishSettings() {
    const [interval, setIntervalValue] = useState<PublishInterval>(1)
    const [isSaving, setIsSaving] = useState(false)
    const [error, setError] = useState<string | null>(null)

    useEffect(() => {
        const controller = new AbortController()

        fetchPublishSettings(controller.signal)
            .then((settings) => {
                setIntervalValue(settings.publishIntervalSeconds)
                setError(null)
            })
            .catch((caughtError: unknown) => {
                if (!controller.signal.aborted) {
                    setError(
                        caughtError instanceof Error
                            ? caughtError.message
                            : 'Could not load update rate',
                    )
                }
            })

        return () => controller.abort()
    }, [])

    const update = async (nextInterval: PublishInterval) => {
        setIsSaving(true)

        try {
            const settings = await updatePublishInterval(nextInterval)
            setIntervalValue(settings.publishIntervalSeconds)
            setError(null)
        } catch (caughtError: unknown) {
            setError(
                caughtError instanceof Error ? caughtError.message : 'Could not change update rate',
            )
        } finally {
            setIsSaving(false)
        }
    }

    return { interval, isSaving, error, update }
}
