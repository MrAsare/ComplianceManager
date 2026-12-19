import { ActivityHistory } from "../types/obligation";

interface ObligationHistoryProps {
    obligationHistory: ActivityHistory[];
}


function ObligationHistory({ obligationHistory }: ObligationHistoryProps) {




    return (
        <div className="flex flex-col">
            {
                obligationHistory.map((historyItem, index) => (
                    <div tabIndex={index} className="text-sm bg-base-100 border-base-300 border mx-auto">
                        <div className="bg-amber-200">{`${historyItem.action} on ${historyItem.timestamp.split("T")[0].split(".")[0]}`}</div>
                        {historyItem.changes.map((change, index) => (
                            <div key={`${change.propertyName}-${index}`}>{` ${change.oldValue ? "Updated" : "Added"} ${change.propertyName} ${change.oldValue} ${change.oldValue ? "=>" : ""}  ${change.newValue}`}</div>
                        ))}
                    </div>
                ))
            }
        </div>
    )

}
export default ObligationHistory
