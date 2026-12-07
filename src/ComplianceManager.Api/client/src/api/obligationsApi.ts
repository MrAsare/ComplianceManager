import type { CreateObligationDto, Obligation, UpdateObligationDto} from "../types/obligation";
import { apiRequest } from "./api";

const api = "http://localhost:5143/api/Obligations";

export function getObligations() : Promise<Obligation[]> {
    return apiRequest(api) as Promise<Obligation[]>;
}

export function getObligation(id : number) : Promise<Obligation | null> {
    const newUrl = `${api}/${id}`;
    return apiRequest<Obligation>(newUrl)
}

export function createObligation(obligation : CreateObligationDto) : Promise<Obligation> {
    const formData = new FormData();

    formData.append("title", obligation.title);
    formData.append("dueOn", obligation.dueOn);

    obligation.attachments.forEach(file => {
        formData.append("attachments", file);
    });

    console.log([...formData.entries()]);

    return apiRequest<Obligation>(api, {
        method: "POST",
        body: formData
    }) as Promise<Obligation>;
}

export function updateObligation(obligation : UpdateObligationDto, id : number) : Promise<Obligation> {
    const formData = new FormData();

    formData.append("title", obligation.title);
    formData.append("dueOn", obligation.dueOn);

    obligation.attachments.forEach(file => {
        formData.append("attachments", file);
    });

    console.log([...formData.entries()]);

    return apiRequest<Obligation>(api, {
        method: "POST",
        body: formData
    }) as Promise<Obligation>;
}