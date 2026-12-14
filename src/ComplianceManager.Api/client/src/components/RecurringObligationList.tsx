import { Link } from 'react-router'
import type { RecurringObligation } from '../types/obligation.js'

interface ObligationListProps {
    recurringObligations: RecurringObligation[]
}
function RecurringObligationList(obligationsProps: ObligationListProps) {

    return (
        <main>
            <h1>Recurring Obligations</h1>
            {obligationsProps.recurringObligations.map((recurringObligation: RecurringObligation) => (
                <div key={recurringObligation.id}>
                    <Link to={`/recurringobligations/${recurringObligation.id}`}>
                        <h3>{recurringObligation.id} - {recurringObligation.title} - {recurringObligation.isActive ? "Active" : "Inactive"} - {recurringObligation.recurrenceFrequency}</h3>
                    </Link>
                </div>
            ))}
        </main>
    )
}
export default RecurringObligationList
