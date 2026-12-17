import { apiRequest } from '../api/api.js';
import type { ObligationAttachment } from '../types/obligation.js';

interface AttachmentsListProps {
    attachments: ObligationAttachment[]
}
function AttachmentsList({ attachments }: AttachmentsListProps) {

    async function handleAttachmentClick(attachmentId: number) {
        try {
            const result = await apiRequest<{ url: string }>(
                `http://localhost:5143/api/Attachments/${attachmentId}`,
            );

            // if (result) {
            //     window.open(result.url, "_blank", "noopener,noreferrer");
            // }
            // //Report error
            console.log(result?.url)
        }
        catch (error) {
            console.error("Failed to open attachment:", error);
        }
    }

    return (
        <fieldset className='list flex rounded-box flex-col w-full max-w-4xl mx-auto'>
            <legend className='fieldset-legend text-lg'>Attachments</legend>
            {attachments && attachments.map((attachment: ObligationAttachment) => (
                <li key={attachment.id} className='list-row'>
                    <button
                        key={attachment.id}
                        onClick={() => handleAttachmentClick(attachment.id)}
                        className="text-blue-600 hover:underline cursor-pointer"
                    >
                        {attachment.originalFileName}
                    </button>
                </li>
            ))}
        </fieldset>
    )
}
export default AttachmentsList
