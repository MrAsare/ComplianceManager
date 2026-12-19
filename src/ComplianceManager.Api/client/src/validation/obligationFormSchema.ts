import { z } from "zod";
import { RecurrenceFrequencies } from "../types/obligation";

export const obligationFormSchema = z.object({
    title: z.string().trim().min(1, "Title is required")
        .max(200, "Title cannot exceed 200 characters"),

    dueOn: z.string().min(1, "Due date is required"),

    attachments: z.array(z.instanceof(File))
        .max(5, "Maximum 5 attachments allowed").optional(),

    isRecurring: z.boolean().optional(),

    isComplete: z.boolean().optional(),

    isActive: z.boolean().optional(),

    recurrenceFrequency: z.enum(RecurrenceFrequencies).optional().nullable(),

}).superRefine((data, ctx) => {

    if (data.isRecurring && !data.recurrenceFrequency) {
        ctx.addIssue({
            code: "custom",
            path: ["recurrenceFrequency"],
            message: "Please select a recurrence frequency"
        });
    }

    if (data.isRecurring && data.isComplete) {
        ctx.addIssue({
            code: "custom",
            path: ["recurrenceFrequency"],
            message: "Cannot be complete and reccurring"
        });
    }
});;
