import { type Location } from "../types/types";

export default function LocationForm({ input, setInput }: {
    input: Location,
    setInput: (input: Location) => void
}) {
    const handleChange = (e: React.ChangeEvent<HTMLInputElement, HTMLInputElement> |
        React.ChangeEvent<HTMLTextAreaElement, HTMLTextAreaElement>) => {
        const target = e.target;
        const name = target.name;
        let value: string | boolean = target.value;
        if (name == "isDefault") {
            value = (e as React.ChangeEvent<HTMLInputElement>).target.checked;
            value != value;
        }
        setInput({
            ...input,
            [name]: value,
            parish: "hamilton parish",
            postcode: "CR03",
            distance: 12.54,
            latitude: 36.0230,
            longitude: 64.2334,
        })
        // setInput({ ...input, [name]: value });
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
                <input type="checkbox" name="useCollectionPoint" />
                <label>Use a neighbourhood collection point</label>
            </div>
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
    );
}
