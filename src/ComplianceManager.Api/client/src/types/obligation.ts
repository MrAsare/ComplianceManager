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

export interface ObligationFilterDTO {
    search?: string;
    dueFrom?: string;
    dueTo?: string;
    isComplete?: boolean;
    hasAttachments?: boolean;
}

export interface UpdateObligationDto {
    title?: string;
    dueOn?: string;
    attachments?: File[];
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
    isActive?: boolean
    recurrenceFrequency?: RecurrenceFrequency;
}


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

export const RecurrenceFrequencies = [
    "Daily",
    "Weekly",
    "Monthly",
    "Quarterly",
    "Annually"
] as const;

export const ActionType = {
    Create: "Create",
    Delete: "Delete",
    Update: "Update",
    Add: "Add",
    Complete: "Complete",
    Incomplete: "Incomplete"
} as const;

export const EntityType = {
    Obligation: "Obligation",
    RecurringObligation: "RecurringObligation",
} as const;

export type RecurrenceFrequency = typeof RecurrenceFrequencies[number];
export type ActionTypeValue = (typeof ActionType)[keyof typeof ActionType];
export type EntityTypeValue = (typeof EntityType)[keyof typeof EntityType];

export interface ActivityHistoryDto {
    entityId: string,
    entityType: EntityTypeValue
}

export interface ActivityHistory {
    id: number;
    ownerId: string;
    action: ActionTypeValue;
    timestamp: string;
    entityId: number;
    entityType: EntityTypeValue;
    description: string;
    changes?: ActivityChange[];
}

export interface ActivityChange {
    propertyName: string,
    oldValue?: string,
    newValue?: string,
}
