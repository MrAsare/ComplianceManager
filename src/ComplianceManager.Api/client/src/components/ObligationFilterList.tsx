import { useState } from "react";


interface ObligationListProps {
    onUpdateFilters: (obligationFilter: URLSearchParams) => void
}


function ObligationFilterList({ onUpdateFilters }: ObligationListProps) {
    const [tempFilterParams, setTempFilterParams] = useState<URLSearchParams>(new URLSearchParams())
    const [searchParam, setSearchParam] = useState<string>()

    return (

        <div className='bg-base-300  flex items-center gap-4 p-4'>Filters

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
        </div>)

} export default ObligationFilterList
