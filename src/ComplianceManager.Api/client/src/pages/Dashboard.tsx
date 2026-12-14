import { useEffect, useState } from 'react'
import { getRecurringObligations } from '../api/obligationsApi.js'
import RecurringObligationList from '../components/RecurringObligationList.js'
import { RecurringObligation } from '../types/obligation.js'



function Dashboard() {
    const [recurringObligations, setRecurringObligations] = useState<RecurringObligation[]>([])


    async function loadRecurring() {
        const response = await getRecurringObligations()
        if (!response) {
            throw new Error("No recurring obligations returned");
        }

        setRecurringObligations(response)
    }

    useEffect(() => {
        loadRecurring()
    }, []);

    return (
        <main>
            <ul>
                <RecurringObligationList recurringObligations={recurringObligations} />
            </ul>

        </main >
    )
}
export default Dashboard
