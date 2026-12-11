import { useEffect, useState } from "react";
import { CreateObligationDto, Obligation, ObligationFormData, recurrenceFrequencies, RecurrenceFrequency} from "../types/obligation";

interface ObligationFormProps {
    onSubmit: (data: ObligationFormData) => void;
    initialValues? : Obligation;
}

function ObligationForm({onSubmit, initialValues}: ObligationFormProps) {
    const [isRecurring, setIsRecurring] = useState(initialValues?.isRecurring ?? false);
    const [isComplete, setIsComplete] = useState(initialValues?.isComplete ?? false);

    useEffect(() => {
        setIsComplete(initialValues?.isComplete ?? false);
        setIsRecurring(initialValues?.isRecurring ?? false);
    }, [initialValues]);

    function handleSubmit(event: React.SubmitEvent<HTMLFormElement>) {
        event.preventDefault();
    
        const form = event.currentTarget;
        const formData = new FormData(form);
    
        const data: ObligationFormData = {
            title: formData.get("title") as string,
            dueOn: formData.get("dueOn") as string,
            attachments: formData.getAll("attachments") as File[],
            isComplete: (form.elements.namedItem("isComplete") as HTMLInputElement).checked,
            isRecurring: (form.elements.namedItem("isRecurring") as HTMLInputElement).checked,
            recurrenceFrequency: formData.get("recurrenceFrequency") ? formData.get("recurrenceFrequency") as RecurrenceFrequency : null
        };
    
        onSubmit(data);
    }

    return(
        <form onSubmit={handleSubmit}>
            <input name="title" defaultValue={initialValues?.title ?? "" } placeholder="Title" required />
            <input name="dueOn" defaultValue={initialValues?.dueOn.split("T")[0] ?? ""} type="date" required />
            <input name="attachments" type="file" multiple />
            <label>
                <input name ="isComplete" type="checkbox" value="true" checked={isComplete} onChange={(e) => setIsComplete(e.target.checked)}/>
                IsComplete
            </label>
            <label>
                <input name ="isRecurring" type="checkbox" value="true" checked={isRecurring} onChange={(e) => setIsRecurring(e.target.checked)}/>
                isRecurring
            </label>
            {isRecurring && 
                <div>
                <label htmlFor="recurrenceFrequency">Recurrence frequency</label>
        
                <select
                    name="recurrenceFrequency"
                    id="recurrenceFrequency"
                    defaultValue={initialValues?.recurrenceFrequency ?? ""}
                >
                    <option value="" disabled>Select frequency</option>
                    {recurrenceFrequencies.map((frequency) => (
                        <option key={frequency} value={frequency}>
                            {frequency.charAt(0).toUpperCase() + frequency.slice(1)}
                        </option>
                    ))}
                </select>
            </div>
            }
            <button type="submit">{initialValues ? "Update" : "Create"}</button>
        </form>
    )

}

export default ObligationForm