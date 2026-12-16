import { useEffect, useState } from "react";
import { useSearchParams } from "react-router";
import { getRecurringObligations } from "../api/obligationsApi";
import RecurringObligationList from "../components/RecurringObligationList";
import { RecurringObligation } from "../types/obligation";

function ViewRecurringObligations() {
    const [recurringObligations, setRecurringObligations] = useState<RecurringObligation[]>([])
    const [searchParams, setSearchParams] = useSearchParams();

    async function loadRecurring() {
        const response = await getRecurringObligations(searchParams.toString())
        if (!response) {
            throw new Error("No recurring obligations returned");
        }

        setRecurringObligations(response)
    }

    useEffect(() => {
        loadRecurring()
    }, [searchParams]);


    return (
        <main>
            {recurringObligations &&
                <RecurringObligationList onUpdateFilters={(urlSearchParams) => setSearchParams(urlSearchParams)} recurringObligations={recurringObligations} />}
        </main>
    )

}
export default ViewRecurringObligations
