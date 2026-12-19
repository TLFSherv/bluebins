import { createContext, useState } from "react";
import toast, { Toaster } from "react-hot-toast";
import { type ResultStatus } from "../features/bookings/types/types";

export const ResultStatusContext = createContext<React.Dispatch<React.SetStateAction<ResultStatus | undefined>>>(() => undefined);

function ResultStatusBanner({ children }: { children: React.ReactNode }) {
    const [resultStatus, setResultStatus] = useState<ResultStatus>();
    var resultsToDispaly;
    if (resultStatus) {
        if (resultStatus.message.length == 1)
            resultsToDispaly = resultStatus?.message[0];
        else {
            resultsToDispaly = <div className="pl-2 space-y-1 relative">
                <ul>
                    {resultStatus.message.map(error => <li key={error}>{error}</li>)}
                </ul>
            </div>;
        }
        if (resultStatus.success)
            toast.success(resultsToDispaly)
        else
            toast.error(resultsToDispaly, { id: "validation", duration: Infinity });
    }
    return (
        <ResultStatusContext.Provider value={setResultStatus}>
            <div onClick={() => toast.dismiss("validation")}>
                <Toaster position="top-center" containerStyle={{ top: 100, fontSize: 12 }} />
            </div>
            {children}
        </ResultStatusContext.Provider>
    )
}

export default ResultStatusBanner