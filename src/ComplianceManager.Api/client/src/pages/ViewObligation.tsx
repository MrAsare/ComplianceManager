import { useEffect, useState} from 'react'
import { getObligation} from '../api/obligationsApi.js'
import type { Obligation, ObligationAttachment } from '../types/obligation.js'
import { Link, useParams } from 'react-router'


function ViewObligation() {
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
          <div key={attachment.id}><li>{attachment.originalFileName}</li></div>
        ))}
        <Link
            to={`/obligations/${id}/edit`}
            className="button"
        >
            Edit obligation
        </Link>
      </ul>
    </main>
  )
}
export default ViewObligation