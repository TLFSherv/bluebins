import { useContext, useEffect } from "react";
import useAddressSearch from "../hooks/useAddressSearch";
import { type Location, type Suggestion } from "../types/types";
import { ResultStatusContext } from "../../../context/ResultStatusProvider";

export default function LocationForm({ input, setInput }: {
    input: Location,
    setInput: (input: Location) => void
}) {
    const handleChange = (e: React.ChangeEvent<HTMLInputElement, HTMLInputElement> |
        React.ChangeEvent<HTMLTextAreaElement, HTMLTextAreaElement>) => {
        const target = e.target;
        const name = target.name;
        let value: string | boolean = target.value;
        if (name == "sharedCollectionFlag") {
            value = (e as React.ChangeEvent<HTMLInputElement>).target.checked;
            value != value;
        }
        setInput({ ...input, [name]: value });
    }
    return (
        <div className="flex flex-col items-center space-y-6">
            <h1 className="text-center text-3xl font-[Lato] mt-4">
                Collection Location
            </h1>
            <p className="text-center text-lg">
                Please enter the location of your recycling:
            </p>
            <div className="space-x-2 text-sm text-[#BBBABA] self-start px-2">
                <input type="checkbox" name="sharedCollectionFlag" />
                <label>Use a neighbourhood collection point</label>
            </div>
            <div>
                <div className="form-floating w-full">
                    <input
                        type="text"
                        name="address"
                        className="form-control-1"
                        autoComplete="off"
                        value={input.address}
                        onChange={e => handleChange(e)} />
                    <label className="form-label bg-default -translate-y-8 translate-x-1 text-black text-lg rounded-md p-1">Address</label>
                </div>
            </div>
            <AddressDropdown input={input} setInput={setInput} />
        </div>
    );
}

function AddressDropdown({ input, setInput }: {
    input: Location,
    setInput: (input: Location) => void
}) {
    const { searchResults, selectPlace } = useAddressSearch(input.address);
    const displayResult = useContext(ResultStatusContext);
    let addressSuggestions: Suggestion[] = [];
    useEffect(() => {
        if (!searchResults?.success)
            displayResult({ success: false, message: [searchResults?.message ?? "Error with address auto-suggestions."] });
    }, [searchResults?.message]);
    console.log(searchResults);
    const clickHandler = async (placeId: string) => {
        const response = await selectPlace(placeId);
        if (!response.success) {
            displayResult({ success: false, message: [response.message] });
            return;
        }
        // Save results in state with setInput

    }
    return (
        <div>
            <ol className="text-sm divide-y sm:mx-4 w-full">
                {
                    addressSuggestions.map((data, i) => {
                        return (
                            <li
                                className="cursor-pointer p-2"
                                key={i}
                                onClick={async () => await clickHandler(data.placePrediction.placeId)}
                            >
                                {data.placePrediction.text.text}
                            </li>
                        );
                    })
                }
            </ol>
        </div>
    );
}
