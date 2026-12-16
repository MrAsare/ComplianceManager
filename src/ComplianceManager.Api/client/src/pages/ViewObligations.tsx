import { useEffect, useState } from 'react';
import { useSearchParams } from 'react-router';
import { getObligations } from '../api/obligationsApi.js';
import ObligationList from '../components/ObligationList.js';
import type { Obligation } from '../types/obligation.js';


function ViewObligations() {
    const [obligations, setObligations] = useState<Obligation[]>([])
    const [searchParams, setSearchParams] = useSearchParams();

    async function load() {
        const response = await getObligations(searchParams.toString())
        if (!response) {
            throw new Error("No obligations returned");
        }
        setObligations(response)
    }

    useEffect(() => {
        load()
    }, [searchParams]);

    return (
        <main>
            {obligations &&
                <ObligationList onUpdateFilters={(queryParamObject) => setSearchParams(queryParamObject)} obligations={obligations} />}
        </main>
    )
}
export default ViewObligations
