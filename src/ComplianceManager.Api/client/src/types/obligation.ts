export interface Obligation {
    id: number;
    ownerId: string;
    attachments: ObligationAttachment[];

    title: string;
    dueOn: string;
    isComplete: boolean;
    completedAt: string;
    RecurringObligationId : number | null;
    recurringObligation : RecurringObligation | null;
}

export interface RecurringObligation {
    id: number;
    ownerId: string;
    obligations?: Obligation[];

    title: string;
    isActive: boolean;
    recurrenceFrequency: RecurrenceFrequency | null;
    dueOn: string;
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
    isComplete?: boolean;
}

export type ObligationSubmission =
    | CreateObligationDto
    | UpdateObligationDto

export type RecurringObligationSubmission =
    | CreateRecurringObligationDto
    | UpdateRecurringObligationDto

export interface CreateRecurringObligationDto {
    title : string;
    recurrenceFrequency: RecurrenceFrequency;
    attachments: File[];

    dueOn: string;
}

export interface UpdateRecurringObligationDto {
    title : string;
    recurrenceFrequency: RecurrenceFrequency;
    attachments: File[];

    isActive: boolean;
}

export const recurrenceFrequencies = [
    "daily",
    "weekly",
    "monthly",
    "quarterly",
    "annually"
] as const;

export type RecurrenceFrequency = typeof recurrenceFrequencies[number];