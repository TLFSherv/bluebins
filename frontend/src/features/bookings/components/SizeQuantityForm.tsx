import { type Recycling } from "../types/types";

export default function SizeQuantityForm({ input, setInput }:
    {
        input: Recycling,
        setInput: (input: Recycling) => void
    }) {
    function handleChange(e: React.ChangeEvent<HTMLInputElement> | React.MouseEvent<HTMLButtonElement>) {
        const target = e.currentTarget;
        const { name, value } = target;

        const parsedValue = Number.parseInt(value, 10) || 0;
        const isClick = e.type === "click";

        const currentValue = Number(input[name as keyof Recycling]) || 0;
        let newValue = isClick ? parsedValue + currentValue : value;
        const validatedValue = Number.isInteger(newValue) ? Math.max(Number(newValue), 1) : newValue;
        setInput({ ...input, [name]: validatedValue });
    }

    return (
        <div className="space-y-6">
            <h1 className="text-center text-3xl font-[Lato]">
                Size & Quantity
            </h1>
            <p className="text-center text-lg"> Please add the recycling bag size and quantity:</p>
            <div className="space-y-5">
                <NumberValueSelector name="volume" value={input.volume} handleChange={handleChange} />
                <NumberValueSelector name="quantity" value={input.quantity} handleChange={handleChange} />
            </div>
        </div>
    );
}

function NumberValueSelector({ name, value, handleChange }:
    { name: string, value: number, handleChange: (e: React.ChangeEvent<HTMLInputElement> | React.MouseEvent<HTMLButtonElement>) => void }) {
    return (
        <div className="flex justify-evenly">
            <div className="form-floating">
                <input
                    type="number"
                    name={name}
                    className="form-control-1 w-[112px] h-[45px] text-center"
                    autoComplete="off"
                    value={value}
                    onKeyDown={(e) => {
                        // Block '-', '+', and 'e' / 'E'
                        if (["-", "+", "e", "E"].includes(e.key)) {
                            e.preventDefault();
                        }
                    }}
                    onChange={e => {
                        const rawValue = e.target.value;
                        // Reject anything that isn't a positive digit or empty string
                        const val = Number.parseInt(rawValue, 10);
                        if (val > 0 || rawValue == "") {
                            handleChange(e);
                        }
                    }}
                    min={1} />
                <label className="form-label bg-default -translate-y-8 text-black text-base rounded-md p-1">{name}</label>
            </div>
            <button
                name={name}
                value={1}
                type="button"
                className="quantity-btn w-[80px] h-[45px] rounded-lg"
                onClick={(e) => handleChange(e)}>+</button>
            <button
                name={name}
                value={-1}
                type="button"
                className="quantity-btn w-[80px] h-[45px] rounded-lg"
                onClick={(e) => handleChange(e)}>-</button>
        </div>
    );
}