import { useEffect, useState } from "react";

const useDebounce = (searchInput: string, delay: number) => {
    const [result, setResult] = useState("")
    useEffect(() => {
        if (!searchInput && searchInput.length === 0)
            return

        const timeoutId = setTimeout(() => {
            setResult(searchInput)
        }, delay)

        return () => clearTimeout(timeoutId)
    }, [searchInput]);
    return result
}

export default useDebounce;