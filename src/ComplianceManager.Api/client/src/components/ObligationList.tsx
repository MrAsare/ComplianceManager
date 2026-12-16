import { useNavigate } from 'react-router';
import type { Obligation } from '../types/obligation.js';

interface ObligationListProps {
    obligations: Obligation[]
    onUpdateFilters: (obligationFilter: URLSearchParams) => void
}
function ObligationList({ obligations, onUpdateFilters }: ObligationListProps) {
    const navigate = useNavigate();

    return (
        <div>

            <table className="table bg-base-200 rounded-md text-lg w-full">
                <thead>
                    <tr className='text-xl'>
                        <th>Title</th>
                        <th>Due</th>
                        <th>Status</th>
                    </tr>
                </thead>
                <tbody>
                    {obligations && obligations.map((obligation: Obligation) => (
                        <tr
                            key={obligation.id}
                            className="hover:bg-base-300 cursor-pointer"
                            onClick={() => navigate(`/obligations/${obligation.id}`)}
                        >
                            <td>{obligation.title}</td>
                            <td>{obligation.dueOn}</td>
                            <td><span className={`badge ${obligation.isComplete ? "badge-success" : "badge-error"}`}>{obligation.isComplete ? "Complete" : "Incomplete"}</span></td>
                        </tr>
                    ))}
                </tbody>
            </table >

        </div>

    )
}
export default ObligationList
