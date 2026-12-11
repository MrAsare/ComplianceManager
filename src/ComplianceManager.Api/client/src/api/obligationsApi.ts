import type { CreateObligationDto, Obligation, UpdateObligationDto, UpdateObligtationCompleteDto} from "../types/obligation";
import { apiRequest } from "./api";

const api = "http://localhost:5143/api/Obligations";

export function getObligations() : Promise<Obligation[]> {
    return apiRequest(api) as Promise<Obligation[]>;
}

export function getObligation(id? : string) : Promise<Obligation | null> {
    return apiRequest<Obligation>(`${api}/${id}`)
}

export function createObligation(obligation : CreateObligationDto) : Promise<Obligation> {
    const formData = new FormData();

    formData.append("title", obligation.title);
    formData.append("dueOn", obligation.dueOn);
    formData.append("isComplete", String(obligation.isComplete));
    formData.append("isRecurring", String(obligation.isRecurring));

    if (obligation.recurrenceFrequency !== null) {
        formData.append("recurrenceFrequency", obligation.recurrenceFrequency);
    }

    obligation.attachments.forEach(file => {
        formData.append("attachments", file);
    });

    console.log([...formData.entries()]);

    return apiRequest<Obligation>(api, {
        method: "POST",
        body: formData
    }) as Promise<Obligation>;
}

export function updateObligation(obligation : UpdateObligationDto, id : string) : Promise<Obligation> {
    const formData = new FormData();

    formData.append("title", obligation.title);
    formData.append("dueOn", obligation.dueOn);
    formData.append("id", id)

    formData.append("isRecurring", String(obligation.isRecurring));
    
    if (obligation.recurrenceFrequency !== null) {
        formData.append("recurrenceFrequency", obligation.recurrenceFrequency);
    }

    obligation.attachments.forEach(file => {
        formData.append("attachments", file);
    });

    return apiRequest<Obligation>(`${api}/${id}`, {
        method: "PUT",
        body: formData
    }) as Promise<Obligation>;
}

export function deleteObligation(id : string) : Promise<Obligation | null> {
    return apiRequest<Obligation>(`${api}/${id}`, {
        method: "DELETE",
    }) as Promise<Obligation>;
}

export function markObligationComplete(id : string, updateDto : UpdateObligtationCompleteDto ) : Promise<Obligation | null> {
    return apiRequest<Obligation>(`${api}/${id}/completion`, {
        method: "PATCH",
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(updateDto)
    }) as Promise<Obligation>;
}

