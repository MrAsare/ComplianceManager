import { useEffect, useState } from "react";
import { getRecurringObligations } from "../api/obligationsApi";
import RecurringObligationList from "../components/RecurringObligationList";
import { RecurringObligation } from "../types/obligation";

function ViewRecurringObligations() {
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
            {recurringObligations &&
                <RecurringObligationList recurringObligations={recurringObligations} />}
        </main>
    )

}
export default ViewRecurringObligations
