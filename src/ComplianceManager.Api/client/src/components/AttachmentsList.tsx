import type { ObligationAttachment } from '../types/obligation.js';

interface AttachmentsListProps {
    attachments: ObligationAttachment[]
}
function AttachmentsList({ attachments }: AttachmentsListProps) {

    return (
        <fieldset className='list flex rounded-box flex-col w-full max-w-4xl mx-auto'>
            <legend className='fieldset-legend text-lg'>Attachments</legend>
            {attachments && attachments.map((attachment: ObligationAttachment) => (
                <li key={attachment.id} className='list-row'>
                    <div className='text-xs' >
                        {attachment.originalFileName}
                    </div>
                </li>
            ))}
        </fieldset>
    )
}
export default AttachmentsList
