import { authHeaders } from "../auth";

export async function apiRequest(url, options = {}) {
    const headers = await authHeaders();

    const response = await fetch(url, {
        ...options,
        headers: {
            ...headers,
            ...options.headers
        }
    });

    if (!response.ok) {
        const message = await getErrorMessage(response);
        throw new Error(message);
    }

    if (response.status === 204) {
        return null;
    }

    return response.json();
}

async function getErrorMessage(response) {
    const contentType = response.headers.get("content-type");

    if (contentType?.includes("application/json")) {
        const body = await response.json();

        return body.detail || body.title || body.message ||
            `Request failed: ${response.status}`;
    }

    return await response.text() ||
        `Request failed: ${response.status}`;
}