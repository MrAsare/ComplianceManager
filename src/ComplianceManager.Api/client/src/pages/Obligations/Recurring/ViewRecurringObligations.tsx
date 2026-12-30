import { useEffect, useState } from "react";
import { useSearchParams } from "react-router";
import { getRecurringObligations } from "../../../api/obligationsApi";
import FilterBar from "../../../components/FilterBar";
import RecurringObligationList from "../../../components/Obligations/Recurring/RecurringObligationList";
import { RecurrenceFrequencies, RecurringObligation } from "../../../types/obligation";

function ViewRecurringObligations() {
    const [recurringObligations, setRecurringObligations] = useState<RecurringObligation[]>([])
    const [searchParams, setSearchParams] = useSearchParams();
    const [tempFilterParams, setTempFilterParams] = useState<URLSearchParams>(new URLSearchParams())
    const [searchParam, setSearchParam] = useState<string>()
    const [activeValue, setActiveValue] = useState<string>()
    const [frequencyValue, setFrequencyValue] = useState<string>()
    const [hasAttachments, setHasAttachments] = useState<string>()
    const [duefromDate, setDueFromDate] = useState<string>()
    const [dueToDate, setDueToDate] = useState<string>()

    async function loadRecurring() {
        const response = await getRecurringObligations(searchParams.toString())
        if (!response) {
            throw new Error("No recurring obligations returned");
        }

        setRecurringObligations(response)
    }

    useEffect(() => {
        loadRecurring()
    }, [searchParams]);


    return (
        <main>
            {recurringObligations &&
                <div className='max-w-4xl flex gap-2 m-2 flex-col mx-auto'>
                    <FilterBar className='bg-base-300 p-3 flex gap-4 mx-auto w-full items-center'>
                        <select className='btn btn-sm flex' value={activeValue} onChange={(e) => {
                            const params = new URLSearchParams(tempFilterParams);

                            if (e.target.value) {
                                params.set("isActive", String(e.target.value))
                                setActiveValue(e.target.value)
                            }

                            setTempFilterParams(params);
                        }}>

                            <option value="">All</option>
                            <option value="true">Active</option>
                            <option value="false">Inactive</option>
                        </select>



                        <select className='btn btn-sm flex' value={frequencyValue} onChange={(e) => {
                            const params = new URLSearchParams(tempFilterParams);

                            if (e.target.value) {
                                params.set("recurrenceFrequency", String(e.target.value))
                                setFrequencyValue(e.target.value)
                            }

                            setTempFilterParams(params);
                        }}>

                            <option value="">All</option>
                            {RecurrenceFrequencies.map((freq) => (
                                <option key={freq} value={freq}>{freq}</option>
                            ))}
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
                                setActiveValue("")
                                setHasAttachments("")
                                setFrequencyValue("")
                                setDueFromDate("")
                                setDueToDate("")
                                setTempFilterParams(params)
                                setSearchParams(params)
                            }
                            } className='btn btn-active rounded-xl'>Clear filter
                            </button>
                            <button onClick={() => {
                                setSearchParams(tempFilterParams)
                            }
                            } className='btn btn-info rounded-xl'>Search
                            </button>
                        </div>
                    </FilterBar>

                    <RecurringObligationList
                        onUpdateFilters={(urlSearchParams) => setSearchParams(urlSearchParams)}
                        recurringObligations={recurringObligations} />
                </div>
            }
        </main>
    )

}
export default ViewRecurringObligations
