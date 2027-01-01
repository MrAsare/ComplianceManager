import { useNavigate } from 'react-router'
import { createObligation, createRecurringObligation } from '../../api/obligationsApi.js'
import ObligationForm from '../../components/Obligations/ObligationForm.js'
import type { CreateObligationDto, CreateRecurringObligationDto, ObligationFormData } from '../../types/obligation.js'


function CreateObligation() {
    const navigate = useNavigate()

    async function onSubmit(obligation: ObligationFormData) {

        if (obligation.isRecurring && obligation.recurrenceFrequency) {
            const dto: CreateRecurringObligationDto = {
                title: obligation.title,
                dueOn: obligation.dueOn,
                attachments: obligation.attachments,
                recurrenceFrequency: obligation.recurrenceFrequency
            };

            const created = await createRecurringObligation(dto);

            navigate(`/recurringobligations/${created.id}`)

        } else {
            const dto: CreateObligationDto = {
                title: obligation.title,
                dueOn: obligation.dueOn,
                attachments: obligation.attachments
            };

            const created = await createObligation(dto);
            navigate(`/obligations/${created.id}`)
        }



    }

    return (
        <main>
            {<ObligationForm onSubmit={onSubmit} />}
        </main>
    )
}
export default CreateObligation
