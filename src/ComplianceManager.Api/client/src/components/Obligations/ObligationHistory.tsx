import { ActivityHistory } from "../../types/obligation";

interface ObligationHistoryProps {
    obligationHistory: ActivityHistory[];
}


function ObligationHistory({ obligationHistory }: ObligationHistoryProps) {




    return (
        <div className="flex flex-col max-h-48 overflow-scroll">
            {
                [...obligationHistory].reverse().map((historyItem, index) => (
                    <div key={index} className="text-sm bg-base-100 border-base-300 border mx-auto">
                        <div className="bg-amber-200 text-center ">

                            {
                                new Date(historyItem.timestamp).toLocaleString("en-GB", {
                                    day: "2-digit",
                                    month: "short",
                                    year: "numeric",
                                    hour: "2-digit",
                                    minute: "2-digit",
                                    hour12: false
                                })
                            }
                        </div>
                        <div>{historyItem.changes ? "" : `${historyItem.action}`}</div>

                        {historyItem.changes && historyItem.changes.map((change, index) => (
                            <div key={`${change.propertyName}-${index}`}>

                                <div >{`${(change.newValue && change.oldValue) ? "Update" : change.newValue ? "Added" : "Deleted"} ${change.propertyName} ${change.oldValue} ${change.oldValue ? "=>" : ""}  ${change.newValue}`}</div>
                            </div>
                        ))}
                    </div>
                ))
            }
        </div>
    )

}
export default ObligationHistory
