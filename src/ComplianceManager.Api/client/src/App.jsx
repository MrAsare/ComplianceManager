import { useEffect, useState } from 'react'
import { useMsal } from '@azure/msal-react'
import { apiScope, authHeaders } from './auth.js'

const api = 'http://localhost:5143/api/Obligations'
function App() {
  const [obligations, setObligations] = useState([])
  const [title, setTitle] = useState('')
  const [dueOn, setDueOn] = useState('')
  
  const { instance, accounts } = useMsal()
  const objectId = accounts[0]?.idTokenClaims?.oid
  const objectName = accounts[0]?.name


  async function load() {
    const response = await fetch(api, { headers: await authHeaders() })
    if (response.ok) setObligations(await response.json())
  }
  useEffect(() => {
    if (accounts[0]) load()
  }, [accounts])

  async function onSubmit(event) {
    event.preventDefault()
    await fetch(api, {
      method: 'POST',
      headers: await authHeaders(),
      body: JSON.stringify({ title, dueOn }),
    })
    setTitle('')
    setDueOn('')
    await load()
  }
  return (
    <main>
      <h1>Obligations</h1>

{objectId ? (
  <p>Signed in as {objectName}</p>
) : (
  <button type="button" onClick={() => instance.loginRedirect({ scopes: [apiScope] })}>
    Sign in
  </button>
)}

      <form onSubmit={onSubmit}>
        <input
          value={title}
          onChange={(event) => setTitle(event.target.value)}
          placeholder="Title"
          required
        />
        <input
          type="date"
          value={dueOn}
          onChange={(event) => setDueOn(event.target.value)}
          required
        />
        <button type="submit">Add</button>
      </form>
      <ul>
        {obligations.map((obligation) => (
          <li key={obligation.id}>
            {obligation.title} — {obligation.dueOn.slice(0, 10)}  — {obligation.isComplete ? 'Complete' : 'Open'}
          </li>
        ))}
      </ul>
    </main>
  )
}
export default App