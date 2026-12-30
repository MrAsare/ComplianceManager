import { useEffect, useState } from 'react';
import { useSearchParams } from 'react-router';
import { getObligations } from '../../api/obligationsApi.js';
import FilterBar from '../../components/FilterBar.js';
import ObligationList from '../../components/Obligations/ObligationList.js';
import type { Obligation } from '../../types/obligation.js';


function ViewObligations() {
    const [obligations, setObligations] = useState<Obligation[]>([])
    const [finalQueryParams, setFinalQueryParams] = useSearchParams();
    const [tempFilterParams, setTempFilterParams] = useState<URLSearchParams>(new URLSearchParams())
    const [searchParam, setSearchParam] = useState<string>()
    const [completionValue, setCompletionValue] = useState<string>()
    const [hasAttachments, setHasAttachments] = useState<string>()
    const [overdueValue, setHasOverdueValue] = useState<string>()
    const [duefromDate, setDueFromDate] = useState<string>()
    const [dueToDate, setDueToDate] = useState<string>()

    async function load() {
        const response = await getObligations(finalQueryParams.toString())
        if (!response) {
            throw new Error("No obligations returned");
        }
        setObligations(response)
    }

    useEffect(() => {
        load()
    }, [finalQueryParams]);

    return (
        <main>
            {obligations &&
                <div className='max-w-4xl flex gap-2 m-2 flex-col mx-auto'>
                    <FilterBar className='bg-base-300 p-3 flex gap-4 mx-auto w-full items-center'>
                        <select className='btn btn-sm flex' value={completionValue} onChange={(e) => {
                            const params = new URLSearchParams(tempFilterParams);

                            if (e.target.value) {
                                params.set("isComplete", String(e.target.value))
                                setCompletionValue(e.target.value)
                            }


                            setTempFilterParams(params);
                        }}>

                            <option value="">All</option>
                            <option value="true">Complete</option>
                            <option value="false">Incomplete</option>
                        </select>

                        <select className='btn btn-sm flex' value={hasAttachments} onChange={(e) => {
                            const params = new URLSearchParams(tempFilterParams);

                            if (e.target.value) {
                                params.set("hasAttachments", String(e.target.value))
                                setHasAttachments(e.target.value)
                            }

                            setTempFilterParams(params);
                        }}>

                            <option value="">All</option>
                            <option value="true">Attachments</option>
                            <option value="false">No Attachments</option>
                        </select>

                        <select className='btn btn-sm flex' value={overdueValue} onChange={(e) => {
                            const params = new URLSearchParams(tempFilterParams);

                            if (e.target.value) {
                                params.set("isOverdue", String(e.target.value))
                                setHasOverdueValue(e.target.value)
                            }

                            setTempFilterParams(params);
                        }}>

                            <option value="">All</option>
                            <option value="true">Overdue</option>
                            <option value="false">Not Overdue</option>
                        </select>


                        <label>
                            <input type='text' value={searchParam ?? ""} placeholder='Search..' onChange={(e) => {
                                const params = new URLSearchParams(tempFilterParams);

                                const searchValue = e.target.value;

                                if (searchValue) {
                                    setSearchParam(searchValue)
                                    params.set("search", searchValue)
                                } else {
                                    params.delete("isComplete");
                                }
                                setTempFilterParams(params);
                            }
                            } />
                        </label>

                        <input type='date' value={duefromDate ?? ""} onChange={(e) => {
                            const params = new URLSearchParams(tempFilterParams);

                            if (e.target.value) {
                                params.set("dueFrom", e.target.value)
                                setDueFromDate(e.target.value)
                            }
                            setTempFilterParams(params);
                        }
                        } />
                        <input type='date' value={dueToDate ?? ""} onChange={(e) => {
                            const params = new URLSearchParams(tempFilterParams);

                            if (e.target.value) {
                                params.set("dueTo", e.target.value)
                                setDueToDate(e.target.value)
                            }
                            setTempFilterParams(params);
                        }
                        } />



                        <div className='flex gap-2 ml-auto'>
                            <button onClick={() => {
                                const params = new URLSearchParams();
                                setSearchParam("")
                                setCompletionValue("")
                                setHasAttachments("")
                                setHasOverdueValue("")
                                setDueFromDate("")
                                setDueToDate("")
                                setTempFilterParams(params)
                                setFinalQueryParams(params)
                            }
                            } className='btn btn-active rounded-xl'>Clear filter
                            </button>
                            <button onClick={() => {
                                setFinalQueryParams(tempFilterParams)
                            }
                            } className='btn btn-info rounded-xl'>Search
                            </button>

                        </div>
                    </FilterBar>
                    <ObligationList obligations={obligations} />
                </div>
            }
        </main>
    )
}
export default ViewObligations
