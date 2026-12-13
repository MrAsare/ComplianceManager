import { useEffect, useState } from 'react'
import { useParams } from 'react-router'
import { getRecurringObligation, updateRecurringObligation } from '../api/obligationsApi.js'
import RecurringObligationForm from '../components/RecurringObligationForm.js'
import type { RecurringObligation, RecurringObligationSubmission } from '../types/obligation.js'


function EditObligation() {
    const [obligation, setObligation] = useState<RecurringObligation>()
    const { id } = useParams();


    async function load() {
        const response = await getRecurringObligation(id)
        if (!response) {
            throw new Error("No obligations returned");
        }
        setObligation(response)
    }

    useEffect(() => {
        load()
    }, []);

    async function onSubmit(obligation: RecurringObligationSubmission) {
        if (id != undefined && !("dueOn" in obligation)) {
            await updateRecurringObligation(obligation, id);
            await load();
        } else {
            //ERROR add later
        }
    }

    return (
        <main>
            <RecurringObligationForm onSubmit={(obligation) => onSubmit(obligation)} initialValues={obligation} />
        </main>
    )
}
export default EditObligation
