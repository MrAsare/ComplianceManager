import type { ObligationAttachment } from '../types/obligation.js';

interface AttachmentsListProps {
    attachments: ObligationAttachment[] | undefined
    onDelete: (attachmentId: number) => void;
}
function AttachmentsList({ attachments, onDelete }: AttachmentsListProps) {

    return (
        <main>
            <h3>Attachments</h3>
            {attachments && attachments.map((attachment: ObligationAttachment) => (
                <div key={attachment.id}>
                    <h4>{attachment.originalFileName}</h4>
                    <button onClick={() => onDelete(attachment.id)}>
                        Delete
                    </button>
                </div>
            ))}
        </main>
    )
}
export default AttachmentsList
