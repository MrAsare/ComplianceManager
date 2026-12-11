import { ChangeEvent, ChangeEventHandler, useEffect, useState} from 'react'
import { createObligation, getObligations, markObligationComplete, updateObligation} from '../api/obligationsApi.js'
import {  CreateObligationDto, UpdateObligtationCompleteDto, Obligation} from '../types/obligation.js'
import { Link, useParams} from 'react-router'
import ObligationForm from '../components/ObligationForm.js'



function Dashboard() {
  const [obligations, setObligations] = useState<Obligation[]>([])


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

  async function onSubmit(obligation: CreateObligationDto) {
      await createObligation(obligation);
      await load();
}

  async function toggleComplete(event : ChangeEvent<HTMLInputElement>) {

    const dto: UpdateObligtationCompleteDto = {
      isComplete: event.target.checked
  };
      await markObligationComplete(event.target.value,dto)
      await load()
  }


  return (
    <main>
      <h1>Obligations</h1>
      <ObligationForm onSubmit={(obligation) => onSubmit(obligation)}/>
      <ul>
        {obligations.map((obligation : Obligation) => (
          <div key={obligation.id}>
            <Link  to={`/obligations/${obligation.id}`}>
                  <h3>{obligation.id} - {obligation.title} - {obligation.dueOn} - {obligation.isComplete ? "Complete" : "Incomplete"} - {obligation.isRecurring ? "Recurring" : "Non-Recurring"} - {obligation.isRecurring && obligation.recurrenceFrequency}</h3>
            </Link>
            <input type="checkbox" onChange={toggleComplete} value={obligation.id} checked={obligation.isComplete}/>
            </div>
        ))}
      </ul>
    </main>
  )
}
export default Dashboard