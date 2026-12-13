import { useEffect, useState } from 'react'
import { useParams } from 'react-router'
import { getObligation, updateObligation } from '../api/obligationsApi.js'
import ObligationForm from '../components/ObligationForm.js'
import type { Obligation, ObligationAttachment, UpdateObligationDto } from '../types/obligation.js'


function EditObligation() {
    const [obligation, setObligation] = useState<Obligation>()
    const { id } = useParams();


    async function load() {
        const response = await getObligation(id)
        if (!response) {
            throw new Error("No obligations returned");
        }
        setObligation(response)
    }

    useEffect(() => {
        load()
    }, []);

    async function onSubmit(obligation: UpdateObligationDto) {
        if (id != undefined) {
            await updateObligation(obligation, id);
            await load();
        } else {
            //ERROR add later
        }
    }

    return (
        <main>
            <h1>Obligation</h1>
            <ObligationForm onSubmit={(obligation) => onSubmit(obligation)} initialValues={obligation} />
            <ul>
                {obligation?.title}
                {obligation?.attachments.map((attachment: ObligationAttachment) => (
                    <div key={attachment.id}><li>{attachment.originalFileName}</li></div>
                ))}
            </ul>
        </main>
    )
}
export default EditObligation
