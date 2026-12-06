import { ChangeEvent, useEffect, useState, type SubmitEvent } from 'react'
import { useMsal } from '@azure/msal-react'
import { getObligations, createObligation, getObligation } from '../api/obligationsApi.js'
import { CreateObligationDto, Obligation, ObligationAttachment } from '../types/obligation.js'
import { apiScope } from '../auth.js'
import { Link, useParams } from 'react-router'



function Dashboard() {
  const [obligations, setObligations] = useState<Obligation[]>([])
  const [title, setTitle] = useState('')
  const [dueOn, setDueOn] = useState('')
  const [attachments, setAttachments] = useState<File[]>([])
  
  const { instance, accounts } = useMsal()
  const objectId = accounts[0]?.idTokenClaims?.oid
  const objectName = accounts[0]?.name

  async function load() {
    const response = await getObligations()
    if(!response){
        throw new Error("No obligations returned");
    }
    setObligations(response)
  }

  function handleFileChange(event : ChangeEvent<HTMLInputElement>){
    const files = event.target.files;
    if (!files) return;
    const selectedFiles = Array.from(files);
    setAttachments(selectedFiles)
  }

  useEffect(() => {
    if (accounts[0]) load()
  }, [accounts])

  async function onSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault()

    const obligation : CreateObligationDto = {title: title, dueOn: dueOn, attachments: attachments};
    await createObligation(obligation)

    setTitle('')
    setDueOn('')
    setAttachments([])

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
        <input type='file' multiple onChange={handleFileChange}/>
        <button type="submit">Add</button>
      </form>
      <ul>
        {obligations.map((obligation : Obligation) => (
            <Link key={obligation.id} to={`/obligations/${obligation.id}`}>
                    <h3>{obligation.title} - {obligation.dueOn}</h3>
            </Link>
        ))}
      </ul>
    </main>
  )
}
export default Dashboard