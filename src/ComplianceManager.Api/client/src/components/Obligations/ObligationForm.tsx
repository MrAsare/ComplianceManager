import { useState } from "react";
import { z } from "zod";
import { ObligationAttachment, ObligationFormData, RecurrenceFrequencies, RecurrenceFrequency } from "../../types/obligation";
import { obligationFormSchema } from "../../validation/obligationFormSchema";
import AttachmentsList from "../AttachmentsList";
interface ObligationFormProps {
    onSubmit: (data: ObligationFormData, deletedAttachments: Set<number>) => void;
    initialValues?: ObligationFormData;
    previousAttachments?: ObligationAttachment[];
}

function ObligationForm({ onSubmit, initialValues, previousAttachments }: ObligationFormProps) {


    const wasObligationRecurring = (initialValues?.recurrenceFrequency != undefined) && initialValues.isRecurring
    const [isEditingAttachments, setIsEditingAttachments] = useState<boolean>(false);
    const [isCreateRecurring, setIsCreateRecurring] = useState(false);
    const [isActive, setIsActive] = useState(initialValues?.isActive);
    const [isComplete] = useState(initialValues?.isComplete);
    const [markedDelete, setMarkedDelete] = useState<Set<number>>(new Set())

    function handleSubmit(event: React.SubmitEvent<HTMLFormElement>) {
        event.preventDefault();

        const form = event.currentTarget;
        const formData = new FormData(form);

        var data = {
            title: formData.get("title") as string,
            recurrenceFrequency: formData.get("recurrenceFrequency") as RecurrenceFrequency,
            attachments: formData.getAll("attachments") as File[],
            isRecurring: isCreateRecurring,
            dueOn: formData.get("dueOn"),
            isActive: isActive,
            isComplete: isComplete,
        } as ObligationFormData;

        const result = obligationFormSchema.safeParse(data);

        if (!result.success) {
            const errors = z.treeifyError(result.error);
            console.log(errors.properties?.recurrenceFrequency?.errors)
            return;
        }

        onSubmit(data, markedDelete);
    }

    return (
        <>
            <form className="flex text-xl bg-base-200 m-4 p-4 rounded-box flex-col fieldset w-full max-w-4xl gap-3 mx-auto" onSubmit={handleSubmit}>

                <h1 className="text-2xl font-bold">
                    {initialValues ? "Edit task" : "Create task"}
                </h1>

                <fieldset className="fieldset ">
                    <legend className="text-base fieldset-legend">Title</legend>
                    <input className="input input-md w-full" name="title" id="title" defaultValue={initialValues?.title ?? ""} placeholder="Task Title" required />
                </fieldset>

                <fieldset className="fieldset">
                    <legend className="text-base fieldset-legend">Due Date</legend>
                    <input className="input input-md w-full" name="dueOn" id="dueOn" defaultValue={initialValues?.dueOn.split("T")[0] ?? ""} type="date" required />
                </fieldset>

                {!initialValues && (
                    <label className="label cursor-pointer justify-start gap-3">
                        <input
                            type="checkbox"
                            className="checkbox"
                            onChange={e => setIsCreateRecurring(e.target.checked)}
                        />
                        <span className="label-text text-base">Repeat Task</span>
                    </label>
                )}

                {(wasObligationRecurring || isCreateRecurring) && (
                    <fieldset className="fieldset">
                        <legend className="fieldset-legend text-base">
                            Recurrence frequency
                        </legend>

                        <select
                            name="recurrenceFrequency"
                            className="select select-bordered w-full"
                            defaultValue={initialValues?.recurrenceFrequency ?? "Daily"}
                            required
                        >
                            {RecurrenceFrequencies.map(frequency => (
                                <option key={frequency} value={frequency}>
                                    {frequency}
                                </option>
                            ))}
                        </select>
                    </fieldset>
                )}

                {wasObligationRecurring &&
                    <label className="label cursor-pointer justify-start gap-3">
                        <input
                            type="checkbox"
                            className="checkbox"
                            value="true"
                            checked={isActive}
                            onChange={e => setIsActive(e.target.checked)}
                        />
                        <span className="label-text text-base">Active?</span>
                    </label>
                }

                <fieldset>


                    <div className="flex">
                        <legend className="text-base fieldset-legend">Attachments</legend>
                        <button
                            className='btn btn-md'
                            onClick={(e) => {
                                e.preventDefault()
                                setIsEditingAttachments((old) => {
                                    if (old) {
                                        setMarkedDelete(new Set());
                                    }
                                    return !old
                                })
                            }
                            }
                        >{isEditingAttachments ? "Cancel" : "Modify"}
                        </button>
                    </div>
                    <input className="input input-md" name="attachments" type="file" multiple />

                    <AttachmentsList selectedAttachments={markedDelete} isEditing={isEditingAttachments} onSelectAttachment={(id: number) => {
                        setMarkedDelete((oldSet) => {
                            const newSet = new Set(oldSet);
                            if (newSet.has(id)) {
                                newSet.delete(id)
                            } else {
                                newSet.add(id)
                            }
                            return newSet;
                        })
                    }} attachments={previousAttachments} />
                </fieldset>
                <button className="btn btn-md" type="submit">{initialValues ? "Update" : "Create"}</button>
            </form>
        </>
    )

}

export default ObligationForm
