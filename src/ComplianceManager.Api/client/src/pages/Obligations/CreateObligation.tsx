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

            await createRecurringObligation(dto);

        } else {
            const dto: CreateObligationDto = {
                title: obligation.title,
                dueOn: obligation.dueOn,
                attachments: obligation.attachments
            };

            await createObligation(dto);
        }

        navigate("/")

    }

    return (
        <main>
            {<ObligationForm onSubmit={onSubmit} />}
        </main>
    )
}
export default CreateObligation
