import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { deleteRecurringObligation, getRecurringObligation } from '../api/obligationsApi.js'
import ViewSingleObligation from '../components/ViewSingleObligation.js'
import type { Obligation, ObligationAttachment, RecurringObligation } from '../types/obligation.js'


function ViewRecurringObligation() {
    const [obligation, setObligation] = useState<RecurringObligation>()
    const { id } = useParams();
    const navigate = useNavigate()

    async function load() {
        const response = await getRecurringObligation(id)
        response?.attachments.forEach((att) => console.log(att))
        if (!response) {
            throw new Error("No obligations returned");
        }
        setObligation(response)
    }

    async function handleDelete() {
        if (id != undefined) {
            await deleteRecurringObligation(id)
            navigate("/")
        } else {
            //ERROR add in later
        }

    }

    useEffect(() => {
        load()
    }, []);

    return (
        <main>
            <h1>Recurring Obligation</h1>
            <ul>
                {obligation?.title}
                {obligation?.isActive ? "Active" : "Inactive"}
                {obligation?.recurrenceFrequency}
                {obligation?.attachments.map((attachment: ObligationAttachment) => (
                    <div key={attachment.id}><li>{attachment.originalFileName}</li></div>
                ))}

                <Link
                    to={`/recurringobligations/${id}/edit`}
                    className="button"
                >
                    Edit recurring obligation
                </Link>

                <button
                    onClick={handleDelete}
                    className="button"
                >
                    Delete recurring obligation
                </button>
                <br />

                {obligation?.obligations?.map((obligation: Obligation) => (
                    <ul key={obligation.id} >
                        <ViewSingleObligation obligation={obligation} />
                    </ul>
                ))}
            </ul>
        </main>
    )
}
export default ViewRecurringObligation
