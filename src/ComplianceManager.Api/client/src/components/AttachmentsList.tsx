import type { ObligationAttachment } from '../types/obligation.js';

interface AttachmentsListProps {
    attachments: ObligationAttachment[] | undefined
}
function AttachmentsList({ attachments }: AttachmentsListProps) {

    return (
        <main>
            <h3>Attachments</h3>
            {attachments && attachments.map((attachment: ObligationAttachment) => (
                <div key={attachment.id}>
                    <h4>{attachment.originalFileName}</h4>
                </div>
            ))}
        </main>
    )
}
export default AttachmentsList
