import { useEffect, useState } from 'react'
import { createObligation, createRecurringObligation, getObligations, getRecurringObligations } from '../api/obligationsApi.js'
import ObligationForm from '../components/ObligationForm.js'
import ObligationList from '../components/ObligationList.js'
import RecurringObligationList from '../components/RecurringObligationList.js'
import { CreateObligationDto, CreateRecurringObligationDto, Obligation, ObligationFormData, RecurringObligation } from '../types/obligation.js'



function Dashboard() {
    const [obligations, setObligations] = useState<Obligation[]>([])
    const [recurringObligations, setRecurringObligations] = useState<RecurringObligation[]>([])

    async function load() {
        const response = await getObligations()
        if (!response) {
            throw new Error("No obligations returned");
        }
        setObligations(response)
    }

    async function loadRecurring() {
        const response = await getRecurringObligations()
        if (!response) {
            throw new Error("No recurring obligations returned");
        }

        setRecurringObligations(response)
    }

    useEffect(() => {
        load()
        loadRecurring()
    }, []);

    // async function onSubmit(obligation: ObligationFormData) {
    //     await createObligation(obligation);
    //     await load();
    // }

    async function onSubmitRecurring(obligation: ObligationFormData) {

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


        await load();
        await loadRecurring();

    }

    return (
        <main>
            {/* <ObligationForm onSubmit={(obligation) => onSubmit(obligation)} /><br /> */}
            <ObligationForm onSubmit={(obligation) => onSubmitRecurring(obligation)} />
            <ul>
                <ObligationList obligations={obligations} />
                <RecurringObligationList recurringObligations={recurringObligations} />
            </ul>

        </main >
    )
}
export default Dashboard
