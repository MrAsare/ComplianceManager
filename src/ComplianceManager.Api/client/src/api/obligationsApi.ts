import type { CreateObligationDto, Obligation} from "../types/obligation";
import { apiRequest } from "./api";

const api = "http://localhost:5143/api/Obligations";

export function getObligations() : Promise<Obligation[]> {
    return apiRequest(api) as Promise<Obligation[]>;
}

export function createObligation(obligation : CreateObligationDto, attachments: File[] = []) : Promise<Obligation> {
    const formData = new FormData();

    formData.append("title", obligation.title);
    formData.append("dueOn", obligation.dueOn);

    attachments.forEach(file => {
        formData.append("attachments", file);
    });

    return apiRequest<Obligation>(api, {
        method: "POST",
        body: formData
    }) as Promise<Obligation>;
}