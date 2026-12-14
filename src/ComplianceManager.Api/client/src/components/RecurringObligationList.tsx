import { useNavigate } from 'react-router';
import type { RecurringObligation } from '../types/obligation.js';

interface ObligationListProps {
    recurringObligations: RecurringObligation[]
}
function RecurringObligationList({ recurringObligations }: ObligationListProps) {
    const navigate = useNavigate();

    return (
        <table className="table max-w-4xl bg-base-200 m-4 p-4 text-lg w-full mx-auto">
            <thead>
                <tr className='text-xl'>
                    <th>Title</th>
                    <th>Date Due</th>
                    <th>Frequency</th>
                    <th>Active?</th>
                </tr>
            </thead>
            <tbody>
                {recurringObligations && recurringObligations.map((obligation: RecurringObligation) => (
                    <tr
                        key={obligation.id}
                        className="hover:bg-base-300 cursor-pointer"
                        onClick={() => navigate(`/recurringobligations/${obligation.id}`)}
                    >
                        <td>{obligation.title}</td>
                        <td>{obligation.dueOn}</td>
                        <td>{obligation.recurrenceFrequency}</td>
                        <td>{obligation.isActive ? "Yes" : "No"}</td>
                    </tr>
                ))}
            </tbody>
        </table>
    )
}
export default RecurringObligationList
