import type { ActivityHistory, ActivityHistoryDto, CreateObligationDto, CreateRecurringObligationDto, Obligation, RecurringObligation, UpdateObligationDto, UpdateRecurringObligationDto } from "../types/obligation";
import { apiRequest } from "./api";

const api = "http://localhost:5143/api/Obligations";
const apiRecurring = "http://localhost:5143/api/RecurringObligations";
const apiAttachments = "http://localhost:5143/api/Attachments";
const apiHistory = "http://localhost:5143/api/ActivityHistory";

export function getObligations(urlSearchParams: string): Promise<Obligation[]> {
    return apiRequest(`${api}${urlSearchParams ? `?${urlSearchParams}` : ''}`) as Promise<Obligation[]>;
}

export function getHistory(dto: ActivityHistoryDto): Promise<ActivityHistory[]> {
    console.log(`${apiHistory}/${dto.entityType}/${dto.entityId}`)
    return apiRequest(`${apiHistory}/${dto.entityType}/${dto.entityId}`) as Promise<ActivityHistory[]>;
}


export function getRecurringObligations(urlSearchParams: string): Promise<RecurringObligation[]> {
    return apiRequest(`${apiRecurring}${urlSearchParams ? `?${urlSearchParams}` : ''}`) as Promise<RecurringObligation[]>;
}

export function getRecurringObligation(id?: string): Promise<RecurringObligation | null> {
    return apiRequest<RecurringObligation>(`${apiRecurring}/${id}`)
}

export function getObligation(id?: string): Promise<Obligation | null> {
    return apiRequest<Obligation>(`${api}/${id}`)
}

export function getAttachmentURL(id: string): Promise<{ url: string } | null> {
    return apiRequest<{ url: string }>(`${apiAttachments}/${id}`)
}

export function createObligation(obligation: CreateObligationDto): Promise<Obligation> {
    const formData = new FormData();

    formData.append("title", obligation.title);
    formData.append("dueOn", obligation.dueOn);

    obligation.attachments.forEach(file => {
        formData.append("attachments", file);
    });

    return apiRequest<Obligation>(api, {
        method: "POST",
        body: formData
    }) as Promise<Obligation>;
}

export function createRecurringObligation(obligation: CreateRecurringObligationDto): Promise<RecurringObligation> {
    const formData = new FormData();

    formData.append("title", obligation.title);
    formData.append("dueOn", obligation.dueOn);
    formData.append("recurrenceFrequency", obligation.recurrenceFrequency);

    obligation.attachments.forEach(file => {
        formData.append("attachments", file);
    });

    return apiRequest<RecurringObligation>(apiRecurring, {
        method: "POST",
        body: formData
    }) as Promise<RecurringObligation>;
}

export function updateObligation(obligation: UpdateObligationDto, id: string): Promise<Obligation> {
    const formData = new FormData();

    if (obligation.title !== undefined)
        formData.append("title", obligation.title);

    if (obligation.dueOn !== undefined)
        formData.append("dueOn", obligation.dueOn);

    formData.append("id", id)

    if (obligation.isComplete !== undefined)
        formData.append("isComplete", String(obligation.isComplete))

    if (obligation.attachments)
        obligation.attachments.forEach(file => {
            formData.append("attachments", file);
        });

    return apiRequest<Obligation>(`${api}/${id}`, {
        method: "PUT",
        body: formData
    }) as Promise<Obligation>;
}

export function updateRecurringObligation(obligation: UpdateRecurringObligationDto, id: string): Promise<RecurringObligation> {
    const formData = new FormData();

    if (obligation.title !== undefined)
        formData.append("title", obligation.title);

    if (obligation.recurrenceFrequency !== undefined)
        formData.append("recurrenceFrequency", obligation.recurrenceFrequency);

    if (obligation.isActive !== undefined)
        formData.append("isActive", String(obligation.isActive));

    if (obligation.dueOn !== undefined)
        formData.append("dueOn", obligation.dueOn)

    formData.append("id", id)

    if (obligation.attachments)
        obligation.attachments.forEach(file => {
            formData.append("attachments", file);
        });

    return apiRequest<RecurringObligation>(`${apiRecurring}/${id}`, {
        method: "PUT",
        body: formData
    }) as Promise<RecurringObligation>;
}

export function deleteObligation(id: string): Promise<Obligation | null> {
    return apiRequest<Obligation>(`${api}/${id}`, {
        method: "DELETE",
    }) as Promise<Obligation>;
}

export function deleteRecurringObligation(id: string): Promise<RecurringObligation | null> {
    return apiRequest<RecurringObligation>(`${apiRecurring}/${id}`, {
        method: "DELETE",
    }) as Promise<RecurringObligation>;
}

export function deleteAttachment(id: string): Promise<RecurringObligation | null> {
    return apiRequest<RecurringObligation>(`${apiAttachments}/${id}`, {
        method: "DELETE",
    }) as Promise<RecurringObligation>;
}

export function deleteAttachments(ids: Set<number>): Promise<RecurringObligation | null> {
    return apiRequest<RecurringObligation>(`${apiAttachments}`, {
        method: "DELETE",
        body: JSON.stringify({ attachmentIDs: [...ids] })
    }) as Promise<RecurringObligation>;
}

