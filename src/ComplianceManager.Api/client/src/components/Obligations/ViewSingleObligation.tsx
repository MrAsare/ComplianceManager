import { useNavigate } from 'react-router'
import type { ActivityHistory, Obligation } from '../../types/obligation.js'
import AttachmentsList from '../AttachmentsList.js'
import ObligationHistory from './ObligationHistory.js'

interface ObligationListProps {
    obligation: Obligation
    obligationHistory?: ActivityHistory[]
    onDeleteObligation: (id: number) => void
    onMarkComplete: (id: number, isComplete: boolean) => void
    onDeleteAttachment: (id: number) => void
}

function ViewSingleObligation({ obligation,
    obligationHistory,
    onDeleteObligation,
    onMarkComplete,
    onDeleteAttachment,
}: ObligationListProps) {

    const navigate = useNavigate();

    return (
        <div className="flex text-xl bg-base-200 m-4 p-2 rounded-box flex-col fieldset w-full max-w-4xl gap-1 mx-auto">
            <div className="flex justify-end w-full">{obligation.isComplete
                ? <span className="badge badge-success">Complete</span>
                : <span className="badge badge-ghost">Incomplete</span>}
            </div>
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
                <AttachmentsList onDeleteAttachment={onDeleteAttachment} attachments={obligation.attachments} />
            </div>
            }

            <div className='flex mx-auto gap-2'>
                <button className='btn btn-lg btn-ghost btn-error max-w-xl' onClick={() => onDeleteObligation(obligation.id)}>
                    Delete
                </button>
                <button className='btn btn-lg btn-ghost btn-primary max-w-xl' onClick={() => navigate(`/obligations/${obligation.id}/edit`)}>
                    Edit
                </button>
                <button className={`btn btn-lg btn-ghost ${obligation.isComplete ? "btn-error" : "btn-success"} max-w-xl`} onClick={() => {
                    const newStatus = !obligation.isComplete
                    onMarkComplete(obligation.id, newStatus)
                }}>
                    {obligation.isComplete ? "Mark Incomplete" : "Mark Complete"}
                </button>
                <div className='flex flex-col'>

                </div>

            </div>

            {obligationHistory &&
                <ObligationHistory obligationHistory={obligationHistory} />
            }
        </div >

    )
}
export default ViewSingleObligation
