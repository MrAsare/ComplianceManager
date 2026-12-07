import { useEffect, useState, type SubmitEvent } from 'react'
import { createObligation, getObligation } from '../api/obligationsApi.js'
import type {CreateObligationDto, Obligation, ObligationAttachment } from '../types/obligation.js'
import { Form, useParams } from 'react-router'
import ObligationForm from '../components/ObligationForm.js'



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

  async function onSubmit(obligation: CreateObligationDto) {
    await createObligation(obligation);
    await load();
}

  return (
    <main>
      <h1>Obligation</h1>
      <ObligationForm onSubmit={onSubmit} initialValues={obligation} />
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