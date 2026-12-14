export interface Obligation {
    id: number;
    ownerId: string;
    attachments: ObligationAttachment[];
    title: string;
    dueOn: string;

    isComplete: boolean;
    completedAt: string;
    RecurringObligationId: number | null;
    recurringObligation: RecurringObligation | null;
}

export interface RecurringObligation {
    id: number;
    ownerId: string;
    attachments: ObligationAttachment[];
    title: string;
    dueOn: string;

    isActive: boolean;
    recurrenceFrequency: RecurrenceFrequency
    obligations?: Obligation[];
}

export interface ObligationAttachment {
    id: number;
    obligationId: number;
    originalFileName: string;
}

export interface CreateObligationDto {
    title: string;
    dueOn: string;
    attachments: File[];
}

export interface UpdateObligationDto {
    title: string;
    dueOn: string;
    attachments: File[];
    isComplete?: boolean;
    completedAt?: string;
}



export interface UpdateObligtationCompleteDto {
    isComplete: boolean
}

export interface ObligationFormData {
    title: string;
    dueOn: string;
    attachments: File[];

    isRecurring?: boolean;
    isComplete?: boolean;
    completedAt?: string;
    isActive?: boolean
    recurrenceFrequency?: RecurrenceFrequency;
}

// export type ObligationSubmission =
//     | CreateObligationDto
//     | UpdateObligationDto

// export type RecurringObligationSubmission =
//     | CreateRecurringObligationDto
//     | UpdateRecurringObligationDto

export interface CreateRecurringObligationDto {
    title: string;
    recurrenceFrequency: RecurrenceFrequency;
    attachments: File[];

    dueOn: string;
}

export interface UpdateRecurringObligationDto {
    title: string;
    recurrenceFrequency: RecurrenceFrequency;
    attachments: File[];

    isActive?: boolean;
}

export const recurrenceFrequencies = [
    "Daily",
    "Weekly",
    "Monthly",
    "Quarterly",
    "Annually"
] as const;

export type RecurrenceFrequency = typeof recurrenceFrequencies[number];
