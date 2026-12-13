import { PublicClientApplication } from '@azure/msal-browser';
export const apiScope = 'api://72b39ff8-e7b1-4e33-8b5e-38dcc6fdc266/Obligations.ReadWrite'

export const msalInstance = new PublicClientApplication({
    auth: {
        clientId: '46b6d0ba-76b5-40f6-9398-88976fea9b6e',
        authority: 'https://login.microsoftonline.com/04bdb5b6-dd8c-4669-afb7-a1c604b33561',
        redirectUri: 'http://localhost:5173',
    },
})

export async function authHeaders() {
    const account = msalInstance.getAllAccounts()[0];

    if (!account) {
        throw new Error("No authenticated account found");
    }

    const result = await msalInstance.acquireTokenSilent({
        account,
        scopes: [apiScope],
        redirectUri: `${window.location.origin}/blank.html`,
    });

    return {
        Authorization: `Bearer ${result.accessToken}`,
    };
}
