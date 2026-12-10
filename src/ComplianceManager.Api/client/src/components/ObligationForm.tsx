import { CreateObligationDto, Obligation, ObligationFormData} from "../types/obligation";

interface ObligationFormProps {
    onSubmit: (data: ObligationFormData) => void;
    initialValues? : Obligation;
}

function ObligationForm({onSubmit, initialValues}: ObligationFormProps) {

    function handleSubmit(event: React.SubmitEvent<HTMLFormElement>) {
        event.preventDefault();
    
        const form = event.currentTarget;
        const formData = new FormData(form);
    
        const data: ObligationFormData = {
            title: formData.get("title") as string,
            dueOn: formData.get("dueOn") as string,
            attachments: formData.getAll("attachments") as File[],
            isComplete: formData.get("isComplete") === "true"
        };
    
        onSubmit(data);
    }

    return(
        <form onSubmit={handleSubmit}>
            <input name="title" defaultValue={initialValues?.title ?? "" } placeholder="Title" required />
            <input name="dueOn" defaultValue={initialValues?.dueOn.split("T")[0] ?? ""} type="date" required />
            <input name="attachments" type="file" multiple />
            <input name = "isComplete" type="checkbox" value="true" defaultChecked={initialValues?.isComplete ?? false }/>
            <button type="submit">Add</button>
        </form>
    )

}

export default ObligationForm