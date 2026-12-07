import { useEffect, useState, type SubmitEvent } from 'react'
import { getObligation } from '../api/obligationsApi.js'
import type {Obligation, ObligationAttachment } from '../types/obligation.js'
import { useParams } from 'react-router'



function Obligation() {
  const [obligation, setObligation] = useState<Obligation>()
  const {id} = useParams();


  async function load() {
    const response = await getObligation(Number(id))
    if(!response){
        throw new Error("No obligations returned");
    }
    setObligation(response)
  }

  useEffect(() => {
    load()
  }, []);

  return (
    <main>
      <h1>Obligation</h1>
      <ul>
        {obligation?.title}
        {obligation?.attachments.map((attachment : ObligationAttachment) => (
          <div key={attachment.id}><li >{attachment.originalFileName}</li></div>
        ))}
      </ul>
    </main>
  )
}
export default Obligation