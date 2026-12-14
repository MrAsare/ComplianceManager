import { useEffect, useState } from 'react';
import { getObligations } from '../api/obligationsApi.js';
import ObligationList from '../components/ObligationList.js';
import type { Obligation } from '../types/obligation.js';


function ViewObligations() {
    const [obligations, setObligations] = useState<Obligation[]>([])

    async function load() {
        const response = await getObligations()
        if (!response) {
            throw new Error("No obligations returned");
        }
        setObligations(response)
    }

    useEffect(() => {
        load()
    }, []);

    return (
        <main>
            {obligations &&
                <ObligationList obligations={obligations} />}
        </main>
    )
}
export default ViewObligations
