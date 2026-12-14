import { useNavigate } from 'react-router'
import type { Obligation } from '../types/obligation.js'
import AttachmentsList from './AttachmentsList.js'

interface ObligationListProps {
    obligation: Obligation | undefined
    onDeleteObligation: (id: number) => void

}
function ViewSingleObligation({ obligation, onDeleteObligation }: ObligationListProps) {

    const navigate = useNavigate();

    if (obligation === undefined) {
        return ("Error loading obligation")
    }

    return (
        <div className="flex text-xl bg-base-200 m-4 p-2 rounded-box flex-col fieldset w-full max-w-4xl gap-1 mx-auto">

            <fieldset className="fieldset w-full max-w-2xl mx-auto p-2">
                <legend className="fieldset-legend text-base">Title</legend>
                <p className="text-lg">{obligation.title}</p>
            </fieldset>
            <fieldset className="fieldset w-full max-w-2xl mx-auto p-2">
                <legend className="fieldset-legend text-base">Due date</legend>
                <p className="text-lg">
                    {obligation.dueOn.split("T")[0]}
                </p>
            </fieldset>

            {obligation.attachments && <div className='mx-auto w-full max-w-2xl'>
                <AttachmentsList attachments={obligation.attachments} />
            </div>
            }

            <div className='flex mx-auto gap-2'>
                <button className='btn btn-lg btn-ghost btn-primary max-w-xl' onClick={() => navigate(`/obligations/${obligation.id}/edit`)}>
                    Edit
                </button>
                <button className='btn btn-lg btn-ghost btn-error max-w-xl' onClick={() => onDeleteObligation(obligation.id)}>
                    Delete
                </button>
            </div>
        </div>

    )
}
export default ViewSingleObligation
