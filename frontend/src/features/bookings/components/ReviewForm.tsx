import { MATERIALS, MONTHS, type Booking, type BookingOptionalDetails, type Material, type Recycling, type ResultStatus } from "../types/types";
import { useContext, useState } from "react";
import { BookingDbService } from "../services/BookingDbService";
import { Toaster, toast } from "react-hot-toast";
import { ResultStatusContext } from "../../../context/ResultStatusProvider";

export default function ReviewForm({ input, setInput }:
    {
        input: Booking,
        setInput: (input: Booking) => void
    }
) {
    const [isAdditionalInfoVisible, setIsAdditionalInfoVisible] = useState<boolean>(false);
    const displayResult = useContext(ResultStatusContext);
    const bookingDate = (input.bookingDate as Date);
    const bookingDateString = `${MONTHS[bookingDate.getMonth()].substring(0, 3)} ${bookingDate.getDate()}`;

    const handleChangeText = (e: React.ChangeEvent<HTMLInputElement, HTMLInputElement> |
        React.ChangeEvent<HTMLTextAreaElement, HTMLTextAreaElement>) => {
        const target = e.target;
        const name = target.name;
        let value: string | boolean = target.value;
        if (name == "isDefault") {
            value = (e as React.ChangeEvent<HTMLInputElement>).target.checked;
            value != value;
        }

        setInput({ ...input, [name]: value });
    }
    function handleChangeMaterials(e: React.ChangeEvent<HTMLInputElement> | React.MouseEvent<HTMLButtonElement>) {
        const target = e.currentTarget;
        const { name, value } = target;

        const parsedValue = Number.parseInt(value, 10) || 0;
        const isClick = e.type === "click";

        const currentValue = Number(input.recycling.recycledMaterials[name as Material]) || 0;
        let newValue = isClick ? parsedValue + currentValue : value;
        const validatedValue = Number.isInteger(newValue) ? Math.max(Number(newValue), 0) : newValue;

        const newRecycledMaterials = { ...input.recycling.recycledMaterials, [name]: validatedValue }
        setInput({ ...input, recycling: { ...input.recycling, recycledMaterials: newRecycledMaterials } });
    }
    const saveOptionalDetails = async () => {
        const optionalDetails: BookingOptionalDetails = {
            additionalInformation: input.additionalInformation,
            recycledMaterials: input.recycling.recycledMaterials
        };
        const response = await BookingDbService.saveOptionalDetails(optionalDetails);
        if (response.success) {
            displayResult({
                success: true,
                message: ["Booking optional details successfully saved"]
            });
        }
        else {
            var errors: string[] = [];
            if (response.error != null) {
                for (const [_, value] of Object.entries(response.error)) {
                    if (value != undefined) {
                        errors.push(value[0]);
                    }
                }
            }
            else {
                errors[0] = response.message;
            }

            toast.error(
                () => (<div className="pl-2 space-y-1 relative">
                    <ul>
                        {errors.map(error => <li key={error}>{error}</li>)}
                    </ul>
                </div>)
                ,
                { id: "validation", duration: Infinity }
            )
        }
    }
    return (
        <div>
            <div onClick={() => toast.dismiss("validation")}>
                <Toaster position="top-center" containerStyle={{ top: 100, fontSize: 12 }} />
            </div>
            <div className="space-y-6 px-2">
                <h1 className="text-center text-3xl font-[Lato]">
                    Booking Review
                </h1>
                <div className="space-y-4">
                    <p className="space-x-2">
                        <span>Your next booking is scheduled for:</span>
                        <span className="border-1 rounded-lg p-1 pl-1">{bookingDateString}</span>
                    </p>
                    <p>
                        You can modify your booking up to one day before the booking date.
                    </p>
                </div>
                <div className="space-y-2">
                    <p className="text-xs">Optional:</p>
                    {isAdditionalInfoVisible &&
                        <div style={{ height: isAdditionalInfoVisible ? "100px" : "160px" }} className={`space-y-7 overflow-y-scroll px-2 pt-8 scrollbar-thin flex flex-col ${isAdditionalInfoVisible ? "shadow-lg rounded-xl" : ""}`}>
                            <MaterialsForm input={input.recycling} handleChange={handleChangeMaterials} />
                            <div className="form-floating">
                                <textarea
                                    name="additionalInformation"
                                    className="form-control-1"
                                    value={input.additionalInformation ?? ""}
                                    onChange={e => handleChangeText(e)} />
                                <label className="form-label bg-default -translate-y-8 translate-x-1 text-black rounded-md p-1 text-lg">Additional information</label>
                            </div>
                            <button className="btn bg-[#34C759] focus:ring-[#34C759] self-center" type="button" onClick={saveOptionalDetails}>
                                Save
                            </button>
                        </div>}
                    <button type="button" onClick={() => setIsAdditionalInfoVisible(prev => !prev)}>
                        {isAdditionalInfoVisible ? "- Hide additional information" : "+ Add additional information"}
                    </button>
                </div>
            </div>
        </div>
    );
}

function MaterialsForm({ input, handleChange }:
    {
        input: Recycling,
        handleChange: (event: React.ChangeEvent<HTMLInputElement> | React.MouseEvent<HTMLButtonElement>) => void
    }) {
    return (
        <div className="space-y-7">
            {MATERIALS.map(material =>
            (
                <div key={material} className="flex justify-evenly">
                    <div className="form-floating">
                        <input
                            type="number"
                            name={material}
                            className="form-control-1 w-[112px] h-[45px] text-center"
                            autoComplete="off"
                            value={input.recycledMaterials[material]}
                            onKeyDown={(e) => {
                                // Block '-', '+', and 'e' / 'E'
                                if (["-", "+", "e", "E"].includes(e.key)) {
                                    e.preventDefault();
                                }
                            }}
                            onChange={e => {
                                const rawValue = e.target.value;
                                const val = Number.parseInt(rawValue, 10);
                                if (val > 0 || rawValue == "") {
                                    handleChange(e);
                                }
                            }}
                            min={0} />
                        <label className="form-label bg-default -translate-y-8 text-black text-base rounded-md p-1">{material}</label>
                    </div>
                    <button
                        value={1}
                        onClick={e => handleChange(e)}
                        name={material}
                        type="button"
                        className="quantity-btn mx-[20px] w-[40px] h-[40px] rounded-full">+</button>
                    <button
                        value={-1}
                        onClick={e => handleChange(e)}
                        name={material}
                        type="button"
                        className="quantity-btn mx-[20px] w-[40px] h-[40px] rounded-full">-</button>
                </div>
            ))}
        </div>
    );
}
