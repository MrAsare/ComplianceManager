import type { ObligationAttachment } from '../types/obligation.js';

interface AttachmentsListProps {
    attachments: ObligationAttachment[] | undefined
    onDelete: (attachmentId: number) => void;
}
function AttachmentsList({ attachments, onDelete }: AttachmentsListProps) {

    return (
        <main>
            <h1>Attachments</h1>
            {attachments && attachments.map((attachment: ObligationAttachment) => (
                <div key={attachment.id}>
                    <h1>{attachment.id}</h1>
                    <h3>{attachment.originalFileName}</h3>
                    <button onClick={() => onDelete(attachment.id)}>
                        Delete
                    </button>
                </div>
            ))}
        </main>
    )
}
export default AttachmentsList
