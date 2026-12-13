import { useEffect, useState } from 'react'
import { useParams } from 'react-router'
import { createObligation, createRecurringObligation, getObligations, getRecurringObligations } from '../api/obligationsApi.js'
import ObligationForm from '../components/ObligationForm.js'
import ObligationList from '../components/ObligationList.js'
import RecurringObligationForm from '../components/RecurringObligationForm.js'
import RecurringObligationList from '../components/RecurringObligationList.js'
import { Obligation, ObligationSubmission, RecurringObligation, RecurringObligationSubmission } from '../types/obligation.js'



function Dashboard() {
    const [obligations, setObligations] = useState<Obligation[]>([])
    const [recurringObligations, setRecurringObligations] = useState<RecurringObligation[]>([])
    const { id } = useParams();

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

    async function onSubmit(obligation: ObligationSubmission) {
        await createObligation(obligation);
        await load();
    }

    async function onSubmitRecurring(obligation: RecurringObligationSubmission) {
        if ("dueOn" in obligation) {
            await createRecurringObligation(obligation);
        }

        await load();
        await loadRecurring();

    }

    return (
        <main>
            <h1>Obligations</h1>
            <ObligationForm onSubmit={(obligation) => onSubmit(obligation)} /><br />
            <RecurringObligationForm onSubmit={(obligation) => onSubmitRecurring(obligation)} />
            <ul>
                <ObligationList obligations={obligations} />
                <RecurringObligationList recurringObligations={recurringObligations} />
            </ul>
        </main>
    )
}
export default Dashboard
