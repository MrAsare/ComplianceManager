import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router'
import { deleteAttachment, deleteObligation, getObligation } from '../api/obligationsApi.js'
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

    async function handleDeleteAttachment(id: string) {
        if (id != undefined) {
            await deleteAttachment(id)
            await load();
        } else {
            //ERROR add in later
        }
    }

    async function handleDeleteObligation(id: string) {
        if (id != undefined) {
            await deleteObligation(id)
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
            <h1>Obligation</h1>
            <ViewSingleObligation
                obligation={obligation}
                onDeleteAttachment={(id) => handleDeleteAttachment(String(id))}
                onDeleteObligation={(id) => handleDeleteObligation(String(id))}
            />
        </main>
    )
}
export default ViewObligation
