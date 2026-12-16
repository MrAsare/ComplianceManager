import { useState } from 'react';
import { useNavigate } from 'react-router';
import { recurrenceFrequencies, type RecurringObligation } from '../types/obligation.js';
import FilterBar from './FilterBar.js';

interface ObligationListProps {
    recurringObligations: RecurringObligation[]
    onUpdateFilters: (obligationFilter: URLSearchParams) => void
}
function RecurringObligationList({ recurringObligations, onUpdateFilters }: ObligationListProps) {
    const navigate = useNavigate();
    const [tempFilterParams, setTempFilterParams] = useState<URLSearchParams>(new URLSearchParams())
    const [searchParam, setSearchParam] = useState<string>()
    const [activeValue, setActiveValue] = useState<string>()
    const [frequencyValue, setFrequencyValue] = useState<string>()
    const [hasAttachments, setHasAttachments] = useState<string>()

    return (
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
                    All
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
                    {recurrenceFrequencies.map((freq) => (
                        <option key={freq} value={freq.toLowerCase()}>{freq}</option>
                    ))}
                    All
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
                    All
                </select>


                <label>
                    <input type='text' value={searchParam ?? ""} placeholder='Search..' onChange={(e) => {
                        const params = new URLSearchParams(tempFilterParams);

                        const searchValue = e.target.value;

                        if (searchValue) {
                            params.set("search", searchValue)
                        } else {
                            params.delete("isComplete");
                        }

                        setTempFilterParams(params);
                    }
                    } />
                </label>

                <div className='flex gap-2 ml-auto'>
                    <button onClick={() => {
                        const params = new URLSearchParams();
                        setSearchParam("")
                        setActiveValue("")
                        setHasAttachments("")
                        setFrequencyValue("")
                        setTempFilterParams(params)
                        onUpdateFilters(params)
                    }
                    } className='btn btn-active rounded-xl'>Clear filter
                    </button>
                    <button onClick={() => {
                        onUpdateFilters(tempFilterParams)
                    }
                    } className='btn btn-info rounded-xl'>Search
                    </button>
                </div>
            </FilterBar>
            <table className='table bg-base-200 rounded-md text-lg w-full' >
                <thead>
                    <tr className='text-xl'>
                        <th>Title</th>
                        <th>Due</th>
                        <th>Frequency</th>
                        <th>Active?</th>
                    </tr>
                </thead>
                <tbody>
                    {recurringObligations && recurringObligations.map((obligation: RecurringObligation) => (
                        <tr
                            key={obligation.id}
                            className="hover:bg-base-300 cursor-pointer"
                            onClick={() => navigate(`/recurringobligations/${obligation.id}`)}
                        >
                            <td>{obligation.title}</td>
                            <td>{obligation.dueOn}</td>
                            <td>{obligation.recurrenceFrequency}</td>
                            <td>{obligation.isActive ? "Yes" : "No"}</td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    )
}
export default RecurringObligationList
