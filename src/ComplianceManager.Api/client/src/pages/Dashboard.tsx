import { ChangeEvent, useEffect, useState, type SubmitEvent } from 'react'
import { getObligations, createObligation} from '../api/obligationsApi.js'
import { CreateObligationDto, Obligation} from '../types/obligation.js'
import { Link} from 'react-router'



function Dashboard() {
  const [obligations, setObligations] = useState<Obligation[]>([])
  const [title, setTitle] = useState('')
  const [dueOn, setDueOn] = useState('')
  const [attachments, setAttachments] = useState<File[]>([])
  

  async function load() {
    const response = await getObligations()
    if(!response){
        throw new Error("No obligations returned");
    }
    setObligations(response)
  }

  useEffect(() => {
    load()
  }, []);

  function handleFileChange(event : ChangeEvent<HTMLInputElement>){
    const files = event.target.files;
    if (!files) return;
    const selectedFiles = Array.from(files);
    setAttachments(selectedFiles)
  }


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