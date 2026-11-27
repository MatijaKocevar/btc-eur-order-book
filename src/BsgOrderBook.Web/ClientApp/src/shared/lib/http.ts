export class ApiError extends Error {
    readonly status: number

    constructor(status: number, message: string) {
        super(message)
        this.name = 'ApiError'
        this.status = status
    }
}

export async function getJson<T>(url: string, signal?: AbortSignal): Promise<T> {
    const response = await fetch(url, { signal })

    if (!response.ok) {
        throw new ApiError(response.status, `Request failed with status ${response.status}`)
    }

    return (await response.json()) as T
}

export async function putJson<TResponse>(
    url: string,
    body: unknown,
    signal?: AbortSignal,
): Promise<TResponse> {
    const response = await fetch(url, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(body),
        signal,
    })

    if (!response.ok) {
        throw new ApiError(response.status, `Request failed with status ${response.status}`)
    }

    return (await response.json()) as TResponse
}
