import { Link } from 'react-router'
import type { Obligation } from '../types/obligation.js'
import AttachmentsList from './AttachmentsList.js'

interface ObligationListProps {
    obligation: Obligation | undefined
    onDeleteAttachment: (id: number) => void
    onDeleteObligation: (id: number) => void

}
function ViewSingleObligation({ obligation, onDeleteAttachment, onDeleteObligation }: ObligationListProps) {

    if (obligation === undefined) {
        return ("Error loading obligation")
    }

    return (
        <>
            <h2>{obligation.title}</h2>
            <AttachmentsList attachments={obligation.attachments} onDelete={(id) => onDeleteAttachment(id)} />
            <Link
                to={`/obligations/${obligation.id}/edit`}
                className="button"
            >
                Edit obligation
            </Link>
            <button onClick={() => onDeleteObligation(obligation.id)}>
                Delete
            </button>
        </>

    )
}
export default ViewSingleObligation
