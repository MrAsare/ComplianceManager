import { useNavigate } from 'react-router';
import type { Obligation } from '../types/obligation.js';

interface ObligationListProps {
    obligations: Obligation[]
}
function ObligationList({ obligations }: ObligationListProps) {
    const navigate = useNavigate();

    return (
        <table className="table max-w-4xl bg-base-200 m-4 p-4 text-lg w-full mx-auto">
            <thead>
                <tr className='text-xl'>
                    <th>Title</th>
                    <th>Date Due</th>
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
                    </tr>
                ))}
            </tbody>
        </table>
    )
}
export default ObligationList
