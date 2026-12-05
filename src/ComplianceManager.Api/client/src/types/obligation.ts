export interface Obligation {
    id: number;
    title: string;
    dueOn: string;
    isComplete: boolean;
    ownerId: string;
    attachments: ObligationAttachment[];
}

export interface ObligationAttachment {
    id: number;
    obligationId: number;
    originalFileName: string;
    contentType: string;
    sizeBytes: number;
}

export interface CreateObligationDto {
    title: string;
    dueOn: string;
    attachments: File[];
}