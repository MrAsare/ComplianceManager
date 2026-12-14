import { MsalProvider } from '@azure/msal-react'
import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { BrowserRouter } from 'react-router'
import App from './App.js'
import { msalInstance } from './auth.js'
import './index.css'
await msalInstance.initialize()
await msalInstance.handleRedirectPromise()

const rootElement = document.getElementById('root')
if (!rootElement) {
    throw new Error('Root element #root not found. Check index.html.')
}

createRoot(rootElement).render(
    <StrictMode>
        <MsalProvider instance={msalInstance}>
            <BrowserRouter>
                <App />
            </BrowserRouter>
        </MsalProvider>
    </StrictMode>,
)
