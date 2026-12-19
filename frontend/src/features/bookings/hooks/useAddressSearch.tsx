import { useEffect, useState } from "react";
import useDebounce from "./useDebounce";
import type { Response, Suggestion } from "../types/types";
import { AddressSearchService } from "../services/AddressSearchService"


const useAddressSearch = (searchInput: string) => {
    const [searchResults, setSearchResults] = useState<Response<Suggestion[]>>();
    const debouncedSearch = useDebounce(searchInput, 1000);

    useEffect(() => {
        var isCancelled = false;

        if (!debouncedSearch) {
            setSearchResults({
                success: false,
                message: "search is invalid"
            });
            return;
        }

        if (debouncedSearch.length > 18) {
            setSearchResults({
                success: false,
                message: "search must be less than 18 characters",
                result: searchResults?.result
            });
            return;
        }

        const fetchData = async () => {
            console.log("make api call");
            const result = await AddressSearchService.getAddressSuggestions(debouncedSearch);
            if (isCancelled) return;
            setSearchResults(result);
        }
        fetchData();

        return () => {
            isCancelled = true; // mark this run as dead
        }

    }, [debouncedSearch]);

    const selectPlace = async (placedId: string) => {
        return await AddressSearchService.selectPlace(placedId);
    }

    return { searchResults, selectPlace };
}

export default useAddressSearch