import { useState } from 'react';
import { useNavigate } from 'react-router';
import type { Obligation } from '../types/obligation.js';

interface ObligationListProps {
    obligations: Obligation[]
    onUpdateFilters: (obligationFilter: URLSearchParams) => void
}
function ObligationList({ obligations, onUpdateFilters: onSubmitFilters }: ObligationListProps) {
    const navigate = useNavigate();

    const [tempFilterParams, setTempFilterParams] = useState<URLSearchParams>(new URLSearchParams())
    const [searchParam, setSearchParam] = useState<string>()

    return (
        <div className='max-w-4xl mx-auto'>
            <div className='bg-base-300 flex items-center gap-4 p-4'>Filters

                <select className='btn btn-sm flex ' onChange={(e) => {
                    const params = new URLSearchParams(tempFilterParams);

                    if (e.target.value) {
                        params.set("isComplete", String(e.target.value))
                    }

                    setTempFilterParams(params);
                }}>

                    <option value="">All</option>
                    <option value="true">Complete</option>
                    <option value="false">Incomplete</option>
                    All
                </select>


                <label>
                    <input type='text' value={searchParam ?? ""} placeholder='Search..' onChange={(e) => {
                        const params = new URLSearchParams(tempFilterParams);

                        setSearchParam(e.target.value)

                        if (searchParam) {
                            params.set("search", searchParam)
                        }

                        setTempFilterParams(params);
                    }
                    } />
                </label>

                <div className='flex gap-2 ml-auto'>
                    <button onClick={() => {
                        const params = new URLSearchParams();
                        setSearchParam("")
                        setTempFilterParams(params)
                        onSubmitFilters(params)
                    }
                    } className='btn btn-success'>Clear filter
                    </button>
                    <button onClick={() => {
                        onSubmitFilters(tempFilterParams)
                    }
                    } className='btn btn-success'>Search
                    </button>
                </div>
            </div>
            <table className="table bg-base-200 m-4 p-4 text-lg w-full">
                <thead>
                    <tr className='text-xl'>
                        <th>Title</th>
                        <th>Due</th>
                        <th>Status</th>
                    </tr>
                </thead>
                <tbody>
                    {obligations && obligations.map((obligation: Obligation) => (
                        <tr
                            key={obligation.id}
                            className="hover:bg-base-300 cursor-pointer"
                            onClick={() => navigate(`/obligations/${obligation.id}`)}
                        >
                            <td>{obligation.title}</td>
                            <td>{obligation.dueOn}</td>
                            <td><span className={`badge ${obligation.isComplete ? "badge-success" : "badge-error"}`}>{obligation.isComplete ? "Complete" : "Incomplete"}</span></td>
                        </tr>
                    ))}
                </tbody>
            </table >
        </div>
    )
}
export default ObligationList
