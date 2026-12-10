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
}

export interface CreateObligationDto extends ObligationFormData {}

export interface UpdateObligationDto extends ObligationFormData {}

export interface UpdateObligtationCompleteDto {
    isComplete : boolean
}

export interface ObligationFormData {
    title: string;
    dueOn: string;
    attachments: File[];
    isComplete: boolean;
}