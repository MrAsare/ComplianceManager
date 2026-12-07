import { useParams } from "react-router";
import { CreateObligationDto, Obligation } from "../types/obligation";
import { getObligation } from "../api/obligationsApi";
import { useEffect, useState } from "react";

interface ObligationFormProps {
    onSubmit: (data: CreateObligationDto) => void;
}

function ObligationForm({ onSubmit}: ObligationFormProps) {

    const { id } = useParams<{ id: string }>();
    const obligationId = Number(id);
    const [obligation, setObligation] = useState<Obligation| null>(null);

    useEffect(() => {
        async function load() {
            const data = await getObligation(obligationId);
            setObligation(data);
        }

        if (Number.isInteger(obligationId) && obligationId > 0) {
            load();
        }
    }, [obligationId]);


    function handleSubmit(event: React.SubmitEvent<HTMLFormElement>) {
        event.preventDefault();
    
        const form = event.currentTarget;
        const formData = new FormData(form);
    
        const data: CreateObligationDto = {
            title: formData.get("title") as string,
            dueOn: formData.get("dueOn") as string,
            attachments: formData.getAll("attachments") as File[]
        };
    
        onSubmit(data);
    }

    console.log(obligation?.dueOn)

    return(
        <form onSubmit={handleSubmit}>
            <input name="title" defaultValue={obligation?.title ?? "" } placeholder="Title" required />
            <input name="dueOn" defaultValue={obligation?.dueOn.split("T")[0] ?? ""} type="date" required />
            <input name="attachments" type="file" multiple />
            <button type="submit">Add</button>
        </form>
    )

}

export default ObligationForm