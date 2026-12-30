import { useNavigate } from 'react-router';
import type { ActivityHistory, RecurringObligation } from '../../../types/obligation.js';
import AttachmentsList from '../../AttachmentsList.js';
import ObligationHistory from '../ObligationHistory.js';
import ObligationList from '../ObligationList.js';

interface ObligationListProps {
    obligation: RecurringObligation
    obligationHistory?: ActivityHistory[]
    onDeleteObligation: () => void
    onDeleteAttachment: (id: number) => void
}

function ViewSingleRecurringObligation({ obligation, obligationHistory, onDeleteObligation, onDeleteAttachment }: ObligationListProps) {
    const navigate = useNavigate();

    if (obligation === undefined) {
        return ("Error loading obligation")
    }

    return (
        <main>
            <div className="flex text-xl bg-base-200 m-4 p-2 rounded-box flex-col fieldset w-full max-w-4xl gap-1 mx-auto">

                <fieldset className="fieldset w-full max-w-2xl mx-auto ">
                    <legend className="fieldset-legend text-base">Title</legend>
                    <p className="text-lg">{obligation.title}</p>
                </fieldset>
                <fieldset className="fieldset w-full max-w-2xl mx-auto ">
                    <legend className="fieldset-legend text-base">Due date</legend>
                    <p className="text-lg">
                        {obligation.dueOn.split("T")[0]}
                    </p>
                </fieldset>
                <fieldset className="fieldset w-full max-w-2xl mx-auto ">
                    <legend className="fieldset-legend text-base">Frequency</legend>
                    <p className="text-lg">{obligation.recurrenceFrequency}</p>
                </fieldset>
                <fieldset className="fieldset w-full max-w-2xl mx-auto ">
                    <legend className="fieldset-legend text-base">Active?</legend>
                    <p className="text-lg">{obligation.isActive ? "Yes" : "No"}</p>
                </fieldset>

                {obligation.attachments && <div className='mx-auto w-full max-w-2xl'>
                    <AttachmentsList onDeleteAttachment={onDeleteAttachment} attachments={obligation.attachments} />
                </div>
                }

                <div className='flex mx-auto gap-2'>
                    <button className='btn btn-lg btn-ghost btn-primary max-w-xl' onClick={() => navigate(`/recurringobligations/${obligation.id}/edit`)}>
                        Edit
                    </button>
                    <button className='btn btn-lg btn-ghost btn-error max-w-xl' onClick={() => onDeleteObligation()}>
                        Delete
                    </button>
                </div>

                {obligation.obligations &&
                    <ObligationList obligations={obligation.obligations} />
                }

                {obligationHistory &&
                    <ObligationHistory obligationHistory={obligationHistory} />
                }
            </div>
        </main>
    )
}
export default ViewSingleRecurringObligation
