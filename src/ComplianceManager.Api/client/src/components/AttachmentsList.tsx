import { getAttachmentURL } from '../api/obligationsApi.js';
import type { ObligationAttachment } from '../types/obligation.js';

interface AttachmentsListProps {
    attachments: ObligationAttachment[]
    onDeleteAttachment: (attachmentId: number) => void;
}
function AttachmentsList({ attachments, onDeleteAttachment }: AttachmentsListProps) {

    async function handleAttachmentClick(attachmentId: number) {

        const result = await getAttachmentURL(String(attachmentId))

        if (result) {
            window.open(result.url, "_blank", "noopener,noreferrer");
        } else {
            //Add error later
        }
    }

    return (
        <fieldset className='list flex rounded-box flex-col w-full max-w-4xl mx-auto'>
            <legend className='fieldset-legend text-lg'>Attachments</legend>
            {attachments && attachments.map((attachment: ObligationAttachment) => (
                <li key={attachment.id} className='list-row'>
                    <div className='flex gap-2'>
                        <button
                            key={attachment.id}
                            onClick={() => handleAttachmentClick(attachment.id)}
                            className="text-blue-600 hover:underline cursor-pointer"
                        >
                            {attachment.originalFileName}
                        </button>
                        <button
                            className='btn btn-xs btn-error'
                            onClick={() => onDeleteAttachment(attachment.id)}
                        >X</button>
                    </div>
                </li>
            ))}
        </fieldset>
    )
}
export default AttachmentsList
