import { Link } from 'react-router'
import type { RecurringObligation } from '../types/obligation.js'
import AttachmentsList from './AttachmentsList.js'
import ObligationList from './ObligationList.js'

interface ObligationListProps {
    obligation: RecurringObligation | undefined
    onDeleteAttachment: (id: number) => void
    onDeleteObligation: () => void
}

function ViewSingleRecurringObligation({ obligation, onDeleteAttachment, onDeleteObligation }: ObligationListProps) {

    if (obligation === undefined) {
        return ("Error loading obligation")
    }

    return (
        <main>
            <h1>Recurring Obligation</h1>
            <ul>
                {obligation?.title}
                {obligation?.isActive ? "Active" : "Inactive"}
                {obligation?.recurrenceFrequency}
                <AttachmentsList attachments={obligation.attachments} onDelete={(id) => onDeleteAttachment(id)} />

                <Link
                    to={`/recurringobligations/${obligation.id}/edit`}
                    className="button"
                >
                    Edit recurring obligation
                </Link>

                <button
                    onClick={() => onDeleteObligation()}
                    className="button"
                >
                    Delete recurring obligation
                </button>
                <br />
            </ul>
            <ObligationList obligations={obligation.obligations} />
        </main>
    )
}
export default ViewSingleRecurringObligation
