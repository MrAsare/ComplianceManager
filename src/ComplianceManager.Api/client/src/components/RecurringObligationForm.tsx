import { useEffect, useState } from "react";
import {CreateRecurringObligationDto,  ObligationSubmission,  recurrenceFrequencies, RecurrenceFrequency, RecurringObligation, RecurringObligationSubmission, UpdateRecurringObligationDto} from "../types/obligation";



interface ObligationFormProps {
    onSubmit: (data: RecurringObligationSubmission) => void;
    initialValues? : RecurringObligation;
}

function RecurringObligationForm({onSubmit, initialValues}: ObligationFormProps) {
    const [isActive, setIsActive] = useState(initialValues?.isActive ?? false);

    useEffect(() => {
        // setIsComplete(initialValues?.isComplete ?? false);
        // setIsRecurring(initialValues?.isRecurring ?? false);
    }, [initialValues]);

    function handleSubmit(event: React.SubmitEvent<HTMLFormElement>) {
        event.preventDefault();
    
        const form = event.currentTarget;
        const formData = new FormData(form);

        var data = {
            title: formData.get("title") as string,
            recurrenceFrequency: formData.get("recurrenceFrequency") as RecurrenceFrequency,
            attachments: formData.getAll("attachments") as File[],
        }as RecurringObligationSubmission;

        if(initialValues){
            data = {
                ...data,
                isActive: isActive,
            }
        }else{
            data = {
                ...data,
                dueOn: formData.get("dueOn") as string,
            }
        }

        onSubmit(data);

    }
    
    return(
        <form onSubmit={handleSubmit}>
            <input name="title" defaultValue={initialValues?.title ?? "" } placeholder="Title" required />
            <input name="dueOn" defaultValue={initialValues?.dueOn.split("T")[0] ?? ""} type="date" required />
            <input name="attachments" type="file" multiple />
            <label>
                <input name ="isActive" type="checkbox" value="true" checked={isActive} onChange={(e) => setIsActive(e.target.checked)}/>
                IsActive
            </label>
                <label htmlFor="recurrenceFrequency">Recurrence frequency</label>
                <select
                    name="recurrenceFrequency"
                    id="recurrenceFrequency"
                    // defaultValue={initialValues?.recurrenceFrequency ?? ""}
                >
                    <option value="" disabled>Select frequency</option>
                    {recurrenceFrequencies.map((frequency) => (
                        <option key={frequency} value={frequency}>
                            {frequency.charAt(0).toUpperCase() + frequency.slice(1)}
                        </option>
                    ))}
                </select>

            <button type="submit">{initialValues ? "Update" : "Create"}</button>
        </form>
    )

}

export default RecurringObligationForm