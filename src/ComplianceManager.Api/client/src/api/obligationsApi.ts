import { CreateObligationDto, Obligation } from "../types/obligation";
import { apiRequest } from "./api";

const api = "http://localhost:5143/api/Obligations";

export function getObligations() {
    return apiRequest(api);
}

export function createObligation(obligation : CreateObligationDto) {
    return apiRequest(api, {
        method: "POST",
        body: JSON.stringify(obligation)
    });
}