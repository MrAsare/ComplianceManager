import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { MsalProvider } from '@azure/msal-react'
import App from './App.js'
import { msalInstance } from './auth.js'
import { BrowserRouter } from 'react-router'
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