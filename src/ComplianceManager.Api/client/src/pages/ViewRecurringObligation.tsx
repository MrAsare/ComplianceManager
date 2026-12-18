import { useEffect, useState } from 'react'
import { useNavigate, useParams, useSearchParams } from 'react-router'
import { deleteAttachment, deleteRecurringObligation, getRecurringObligation } from '../api/obligationsApi.js'
import ViewSingleRecurringObligation from '../components/ViewSingleRecurringObligation.js'
import type { RecurringObligation } from '../types/obligation.js'


function ViewRecurringObligation() {
    const [obligation, setObligation] = useState<RecurringObligation>()
    const [searchParams, setSearchParams] = useSearchParams();
    const { id } = useParams();
    const navigate = useNavigate()

    async function load() {
        const response = await getRecurringObligation(id)
        if (!response) {
            throw new Error("No obligations returned");
        }
        setObligation(response)
    }

    async function handleDeleteRecurring() {
        if (id != undefined) {
            await deleteRecurringObligation(id)
            navigate("/")
        } else {
            //ERROR add in later
        }

    }

    async function handleDeleteAttachment(id: string) {
        if (id != undefined) {
            await deleteAttachment(id)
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
            {obligation &&
                <ViewSingleRecurringObligation
                    obligation={obligation}
                    onDeleteObligation={() => handleDeleteRecurring()}
                    onUpdateFilters={(urlSearchParams) => setSearchParams(urlSearchParams)}
                    onDeleteAttachment={(id: number) => handleDeleteAttachment(String(id))}
                />
            }
        </main>
    )
}
export default ViewRecurringObligation
