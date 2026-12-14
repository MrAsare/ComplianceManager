import { useEffect, useState } from 'react'
import { getObligations, getRecurringObligations } from '../api/obligationsApi.js'
import ObligationList from '../components/ObligationList.js'
import RecurringObligationList from '../components/RecurringObligationList.js'
import { Obligation, RecurringObligation } from '../types/obligation.js'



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

    return (
        <main>
            <ul>
                <ObligationList obligations={obligations} />
                <RecurringObligationList recurringObligations={recurringObligations} />
            </ul>

        </main >
    )
}
export default Dashboard
