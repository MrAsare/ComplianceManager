import { authHeaders } from "../auth";

export async function apiRequest<T>(url : string, options: RequestInit = {}): Promise<T | null> {
    const headers = new Headers(await authHeaders());

    new Headers(options.headers).forEach((value, key) => {
        headers.set(key, value);
    });

    const body = options.body
    if (body != null && !(body instanceof FormData)) {
      headers.set('Content-Type', 'application/json')
    }

    const response = await fetch(url, {
        ...options,
        headers
    });

    if (!response.ok) {
        throw new Error(await getErrorMessage(response));
    }

    if (response.status === 204) {
        return null;
    }

    return response.json() as Promise<T>;
}

async function getErrorMessage(response : Response) : Promise<string> {
    const contentType = response.headers.get("content-type");

    if (contentType?.includes("application/json")) {
        const body : unknown = await response.json();

        if (typeof body === "object" && body !== null) {
            const error = body as Record<string, unknown>;

            if (typeof error.detail === "string") return error.detail;
            if (typeof error.title === "string") return error.title;
            if (typeof error.message === "string") return error.message;
        }
    } else {
        const message = await response.text();
        if (message) return message;
    }

    return await response.text() ||
        `Request failed: ${response.status}`;
}