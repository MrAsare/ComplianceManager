import { Obligation, ObligationSubmission } from "../types/obligation";



interface ObligationFormProps {
    onSubmit: (data: ObligationSubmission) => void;
    initialValues?: Obligation;
}

function ObligationForm({ onSubmit, initialValues }: ObligationFormProps) {

    function handleSubmit(event: React.SubmitEvent<HTMLFormElement>) {
        event.preventDefault();

        const form = event.currentTarget;
        const formData = new FormData(form);

        var data: ObligationSubmission = {
            title: formData.get("title") as string,
            dueOn: formData.get("dueOn") as string,
            attachments: formData.getAll("attachments") as File[],
            // isComplete: (form.elements.namedItem("isComplete") as HTMLInputElement).checked,
        }

        onSubmit(data);
    }

    return (
        <form onSubmit={handleSubmit}>
            <input name="title" defaultValue={initialValues?.title ?? ""} placeholder="Title" required />
            <input name="dueOn" defaultValue={initialValues?.dueOn.split("T")[0] ?? ""} type="date" required />
            <input name="attachments" type="file" multiple />
            <button type="submit">{initialValues ? "Update" : "Create"}</button>
        </form>
    )

}

export default ObligationForm
