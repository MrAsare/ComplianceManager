import { useEffect, useState} from 'react'
import { getObligations} from '../api/obligationsApi.js'
import {  Obligation} from '../types/obligation.js'
import { Link} from 'react-router'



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


  return (
    <main>
      <h1>Obligations</h1>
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