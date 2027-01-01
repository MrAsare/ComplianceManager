import { getAttachmentURL } from '../api/obligationsApi.js';
import type { ObligationAttachment } from '../types/obligation.js';

interface AttachmentsListProps {
    attachments?: ObligationAttachment[];
    selectedAttachments?: Set<number>;
    isEditing?: boolean;
    onSelectAttachment?: (attachmentId: number) => void;
}
function AttachmentsList({ attachments, isEditing, selectedAttachments, onSelectAttachment }: AttachmentsListProps) {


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
            {attachments && attachments.map((attachment: ObligationAttachment) => (
                <li key={attachment.id} className='list-row'>
                    <div className='flex gap-2'>
                        <button
                            key={attachment.id}
                            onClick={() => handleAttachmentClick(attachment.id)}
                            className="text-blue-600 hover:underline cursor-pointer"
                        >
                            {selectedAttachments?.has(attachment.id) ? <p className='line-through'>{attachment.originalFileName}</p> : attachment.originalFileName}
                        </button>

                        {onSelectAttachment && isEditing &&
                            <button
                                className='btn btn-xs btn-error'
                                onClick={(e) => {
                                    e.preventDefault()
                                    onSelectAttachment(attachment.id)
                                }}
                            >X
                            </button>
                        }
                    </div>
                </li>
            ))}
        </fieldset>
    )
}
export default AttachmentsList
