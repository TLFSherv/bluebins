import type { AddressSearchResponse, Coordinates, IAddressSuggestionService, Suggestion } from "../types/types";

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
                result: data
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
    async selectPlace(placeId: string): Promise<AddressSearchResponse<Coordinates>> {
        try {
            const response = await fetch(
                `https://places.googleapis.com/v1/places/${placeId}?fields=location&key=${this.googleApiKey}`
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
                    lat: data.location.latitude,
                    lng: data.location.longitude
                }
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
    }
}