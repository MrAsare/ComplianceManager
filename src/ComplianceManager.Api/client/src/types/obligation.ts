export interface Obligation {
    id: number;
    title: string;
    dueOn: string;
    isComplete: boolean;
    ownerId: string;
    attachments: ObligationAttachment[];
    isRecurring: boolean;
    recurrenceFrequency: RecurrenceFrequency | null;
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
    isRecurring: boolean;
    recurrenceFrequency: RecurrenceFrequency | null;
}

export const recurrenceFrequencies = [
    "daily",
    "weekly",
    "monthly",
    "quarterly",
    "annually"
] as const;

export type RecurrenceFrequency = typeof recurrenceFrequencies[number];