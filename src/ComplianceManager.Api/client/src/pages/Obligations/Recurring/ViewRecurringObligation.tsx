import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router'
import { deleteAttachment, deleteRecurringObligation, getHistory, getRecurringObligation } from '../../../api/obligationsApi.js'
import ViewSingleRecurringObligation from '../../../components/Obligations/Recurring/ViewSingleRecurringObligation.js'
import { EntityType, type ActivityHistory, type RecurringObligation } from '../../../types/obligation.js'


function ViewRecurringObligation() {
    const [obligation, setObligation] = useState<RecurringObligation>()
    const [activityHistory, setActivityHistory] = useState<ActivityHistory[]>()
    const { id } = useParams();
    const navigate = useNavigate()

    async function load() {
        if (id) {
            const response = await getRecurringObligation(id)
            const responseHistory = await getHistory({ entityType: EntityType.RecurringObligation, entityId: id });
            if (!response) {
                throw new Error("No obligations returned");
            }
            setObligation(response)
            setActivityHistory(responseHistory)
        }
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
            await load()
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
                    obligationHistory={activityHistory}
                    onDeleteObligation={() => handleDeleteRecurring()}
                    onDeleteAttachment={(id: number) => handleDeleteAttachment(String(id))}
                />
            }
        </main>
    )
}
export default ViewRecurringObligation
