import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router'
import { deleteAttachment, deleteObligation, getObligation, markCompletion } from '../api/obligationsApi.js'
import ViewSingleObligation from '../components/ViewSingleObligation.js'
import type { Obligation } from '../types/obligation.js'


function ViewObligation() {
    const [obligation, setObligation] = useState<Obligation>()
    const { id } = useParams();
    const navigate = useNavigate()

    async function load() {
        const response = await getObligation(id)
        if (!response) {
            throw new Error("No obligations returned");
        }
        setObligation(response)
    }

    async function handleDeleteObligation(id: string) {
        if (id != undefined) {
            await deleteObligation(id)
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

    async function handleMarkComplete(id: string, isComplete: boolean) {
        if (id != undefined) {
            console.log("handle complete")

            await markCompletion(id, isComplete)
            await load()
        } else {
            console.log("handle error")
            //ERROR add in later
        }
    }

    useEffect(() => {
        load()
    }, []);

    return (
        <main>
            {obligation &&
                <ViewSingleObligation
                    obligation={obligation}
                    onDeleteObligation={(id) => handleDeleteObligation(String(id))}
                    onMarkComplete={(id: number, isComplete: boolean) => handleMarkComplete(String(id), isComplete)}
                    onDeleteAttachment={(id) => handleDeleteAttachment(String(id))}

                />}
        </main>
    )
}
export default ViewObligation
