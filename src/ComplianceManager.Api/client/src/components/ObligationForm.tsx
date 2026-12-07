import { useParams } from "react-router";
import { CreateObligationDto, Obligation} from "../types/obligation";

interface ObligationFormProps {
    onSubmit: (data: CreateObligationDto) => void;
    initialValues? : Obligation;
}

function ObligationForm({onSubmit, initialValues}: ObligationFormProps) {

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

    return(
        <form onSubmit={handleSubmit}>
            <input name="title" defaultValue={initialValues?.title ?? "" } placeholder="Title" required />
            <input name="dueOn" defaultValue={initialValues?.dueOn.split("T")[0] ?? ""} type="date" required />
            <input name="attachments" type="file" multiple />
            <button type="submit">Add</button>
        </form>
    )

}

export default ObligationForm