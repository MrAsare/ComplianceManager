import { Link } from 'react-router'
import type { Obligation } from '../types/obligation.js'

interface ObligationListProps {
    obligations: Obligation[] | undefined
}
function ObligationList(obligationsProps: ObligationListProps) {

    return (
        <ul className="list">
            <h1>Obligations</h1>
            {obligationsProps.obligations && obligationsProps.obligations.map((obligation: Obligation) => (
                <li className="list-row" key={obligation.id}>
                    <Link to={`/obligations/${obligation.id}`}>
                        <h3>{obligation.id} - {obligation.title} - {obligation.dueOn} - {obligation.isComplete ? "Complete" : "Incomplete"} </h3>
                    </Link>
                    <input type="checkbox" />
                </li>
            ))}
        </ul>
    )
}
export default ObligationList
