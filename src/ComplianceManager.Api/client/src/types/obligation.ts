export interface Obligation {
    id: number;
    title: string;
    dueOn: string;
    isComplete: boolean;
    ownerId: string;
}

export interface CreateObligationDto {
    title: string;
    dueOn: string;
}