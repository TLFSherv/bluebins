import type { AddressSearchResponse, Location, AddressComponents, IAddressSuggestionService, Suggestion, Parishes } from "../types/types";
import { PARISHES } from "../types/types";

export const AddressSearchService: IAddressSuggestionService = {
    googleApiKey: import.meta.env.VITE_GOOGLE_API_KEY,
    async getAddressSuggestions(search: string): Promise<AddressSearchResponse<Suggestion[]>> {
        try {
            const response = await fetch(
                "https://places.googleapis.com/v1/places:autocomplete",
                {
                    method: 'POST',
                    headers: {
                        "Content-Type": "application/json",
                        "X-Goog-Api-Key": this.googleApiKey
                    },
                    body: JSON.stringify({
                        input: search,
                        regionCode: "bm",
                        locationRestriction: {
                            circle: {
                                center: {
                                    latitude: 32.3078,
                                    longitude: -64.7505
                                },
                                radius: 20000
                            }
                        },
                        includedPrimaryTypes: ["geocode", "locality", "street_address"]
                    })
                }
            );
            const data = await response.json();

            if (!response.ok) {
                if (response.status == 400) {
                    return {
                        success: false,
                        message: data.title,
                        error: data.errors
                    };
                }
                throw new Error(data.detail || "Failed to fetch address suggestions");
            }

            return {
                success: true,
                message: "successfully fetched address suggestions",
                result: data.suggestions
            }
        } catch (error: any) {
            if (error.message.includes("Server error")) {
                throw error;
            }
            return {
                success: false,
                message: error.message,
            };
        }

    },
    async selectPlace(placeId: string): Promise<AddressSearchResponse<Location>> {
        try {
            const response = await fetch(
                `https://places.googleapis.com/v1/places/${placeId}?fields=id,displayName,addressComponents,location&key=${this.googleApiKey}`
            );
            const data = await response.json();

            if (!response.ok) {
                if (response.status == 400) {
                    return {
                        success: false,
                        message: "failed to get place data",
                        error: data
                    };
                }
                throw new Error(data.detail || "Failed to get place data");
            }

            return {
                success: true,
                message: "successfully fetched place data",
                result: {
                    mapsId: data.id,
                    address: data.displayName.text,
                    parish: this.getParish(data.addressComponents),
                    latitude: data.location.latitude,
                    longitude: data.location.longitude,
                    type: "location"
                } as Location
            }
        }
        catch (error: any) {
            if (error.message.includes("Server error")) {
                throw error;
            }
            return {
                success: false,
                message: error.message,
            };
        }
    },
    getParish(addressComponents: AddressComponents[]): string {
        console.log(addressComponents);
        for (const component of addressComponents) {
            if (component.types.includes("administrative_area_level_1") ||
                component.types.includes("political")) {
                return PARISHES.find(x => component.longText
                    .toLocaleLowerCase().includes(x)) ?? "";
            }
        }
        return "";
    }
}