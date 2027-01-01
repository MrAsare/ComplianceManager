import { useEffect, useState } from 'react'
import { useLocation, useNavigate, useParams } from 'react-router'
import { deleteAttachments, getObligation, getRecurringObligation, updateObligation, updateRecurringObligation } from '../../api/obligationsApi.js'
import ObligationForm from '../../components/Obligations/ObligationForm.js'
import type { Obligation, ObligationFormData, RecurringObligation, UpdateObligationDto, UpdateRecurringObligationDto } from '../../types/obligation.js'


function EditObligation() {
    const [obligation, setObligation] = useState<Obligation | RecurringObligation>();
    const { id } = useParams();
    const navigate = useNavigate();

    const location = useLocation();
    const isRecurringPath = location.pathname.startsWith("/recurringobligations");


    function toFormValues(obligation: Obligation | RecurringObligation): ObligationFormData {
        const isRecurring = "recurrenceFrequency" in obligation;


        if (isRecurring) {
            const recurringObligation = obligation as RecurringObligation;

            return {
                title: recurringObligation.title,
                dueOn: recurringObligation.dueOn,
                attachments: [],
                isRecurring: true,
                recurrenceFrequency: recurringObligation.recurrenceFrequency,
                isActive: recurringObligation.isActive
            };
        } else {
            const obligation_cast = obligation as Obligation;
            return {
                title: obligation_cast.title,
                dueOn: obligation_cast.dueOn,
                attachments: [],
                isComplete: obligation_cast.isComplete
            };
        }
    }

    async function load() {
        if (!id) return;

        const response = isRecurringPath
            ? await getRecurringObligation(id)
            : await getObligation(id);

        if (!response) {
            throw new Error("No obligation returned");
        }

        setObligation(response);
    }

    useEffect(() => {
        load()
    }, []);

    async function onSubmit(obligation: ObligationFormData, idsToDelete: Set<number>) {

        if (id == undefined) {
            //ERROR add later
            return
        }

        if (isRecurringPath && obligation.recurrenceFrequency) {
            const updateDto: UpdateRecurringObligationDto = {
                title: obligation.title,
                recurrenceFrequency: obligation.recurrenceFrequency,
                attachments: obligation.attachments,
                isActive: obligation.isActive ?? true,
                dueOn: obligation.dueOn
            }

            await updateRecurringObligation(updateDto, id);
        } else {

            const updateDto: UpdateObligationDto = {
                title: obligation.title,
                attachments: obligation.attachments,
                isComplete: obligation.isComplete ?? false,
                dueOn: obligation.dueOn
            }
            await updateObligation(updateDto, id);
        }

        if (idsToDelete.size > 0) {
            await deleteAttachments(idsToDelete);
        }

        navigate('..', { relative: 'path' });
    }

    return (
        <main>
            {obligation && <ObligationForm
                onSubmit={(obligation, deleteIds) => onSubmit(obligation, deleteIds)}
                initialValues={obligation ? toFormValues(obligation) : undefined}
                previousAttachments={obligation.attachments}
            />
            }
        </main>
    )
}
export default EditObligation
