import { useState, useEffect } from "react";
import { type Booking, type Recycling, type Location, type Schedule } from "../types/types";
import { BookingService } from "../services/BookingService";
import toast from "react-hot-toast";

const initBooking: Booking = {
    bookingDate: new Date(2026, 11, 26),
    additionalInformation: "",
    location: {
        type: "location",
        address: "",
        mapsId: "",
        parish: "hamilton parish",
        postcode: "",
        distance: 0,
        latitude: 1,
        longitude: 1,
        isDefault: false
    },
    schedule: null,
    recycling: {
        type: "recycling",
        quantity: 1,
        volume: 0,
        recycledMaterials: {
            tin: 0,
            aluminium: 0,
            glass: 0
        },
        isDefault: false
    }
};

const KEY_MAP = {
    location: "location",
    schedule: "schedule",
    recycling: "recycling"
}

export function useBookingHandler() {
    const [booking, setBooking] = useState<Booking>(initBooking);

    useEffect(() => {
        const getUserBooking = async () => {
            // Check cache if current booking is there 
            // If cache is empty get booking from api
            const result = await BookingService.getCurrentBooking();
            if (!result.success) {
                toast.error(result.message);
                return;
            }
            setBooking(result.result ?? initBooking);
        }
        getUserBooking();
    }, [])

    const setInput = (input: Location | Recycling | Schedule | Booking) => {
        // Set state for the correct Booking property object
        if ("type" in input) {
            const key = KEY_MAP[input.type];
            setBooking(prev => ({ ...prev, [key]: input }));
            return;
        }
        setBooking(input);
    };
    return { booking, setInput };
}