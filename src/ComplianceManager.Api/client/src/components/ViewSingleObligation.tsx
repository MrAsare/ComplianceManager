import { Link } from 'react-router'
import type { Obligation, ObligationAttachment } from '../types/obligation.js'

interface ObligationListProps {
    obligation: Obligation | undefined
}
function ViewSingleObligation(obligationsProps: ObligationListProps) {

    if (obligationsProps.obligation === undefined) {
        return ("Error loading obligation")
    }

    return (
        <>
            {obligationsProps?.obligation.title}
            {obligationsProps.obligation?.attachments.map((attachment: ObligationAttachment) => (
                <div key={attachment.id}><li>{attachment.originalFileName}</li></div>
            ))}
            <Link
                to={`/obligations/${obligationsProps.obligation.id}/edit`}
                className="button"
            >
                Edit obligation
            </Link>
        </>

    )
}
export default ViewSingleObligation
