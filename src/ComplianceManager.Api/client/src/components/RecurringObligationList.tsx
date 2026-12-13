import type { Obligation, RecurringObligation} from '../types/obligation.js'
import { Link} from 'react-router'

interface ObligationListProps {
    recurringObligations: RecurringObligation[]
}
function RecurringObligationList(obligationsProps : ObligationListProps) {

  return (
    <main>
        {obligationsProps.recurringObligations.map((recurringObligation : RecurringObligation) => (
          <div key={recurringObligation.id}>
            <Link  to={`/recurringobligations/${recurringObligation.id}`}>
                  <h3>{recurringObligation.id} - {recurringObligation.title} - {recurringObligation.isActive ? "Active" : "Inactive"} - {recurringObligation.recurrenceFrequency}</h3>
                  {/* {recurringObligation.obligations?.map((obligation : RecurringObligation) =>(
                      <ul key={obligation.id}>{obligation.id} - {obligation.dueOn}</ul>
                  ))} */}
            </Link>
            </div>
        ))}
    </main>
  )
}
export default RecurringObligationList