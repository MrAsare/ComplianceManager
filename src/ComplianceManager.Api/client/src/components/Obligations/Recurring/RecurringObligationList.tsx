import { useNavigate } from 'react-router';
import { type RecurringObligation } from '../../../types/obligation.js';

interface ObligationListProps {
    recurringObligations: RecurringObligation[]
    onUpdateFilters: (obligationFilter: URLSearchParams) => void
}
function RecurringObligationList({ recurringObligations }: ObligationListProps) {
    const navigate = useNavigate();


    return (
        <div>

            <table className='table bg-base-200 rounded-md text-lg w-full' >
                <thead>
                    <tr className='text-xl'>
                        <th>Title</th>
                        <th>Due</th>
                        <th>Frequency</th>
                        <th>Status</th>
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
                            <td><span className={`badge ${obligation.isActive ? "badge-success" : "badge-error"}`}>{obligation.isActive ? "Active" : "Inactive"}</span></td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    )
}
export default RecurringObligationList
