import { z } from 'zod'

export const LocationSchema = z.object({
    type: z.literal("location").readonly(),
    address: z.string("Not a string").nonoptional("Please enter a address"),
    mapsId: z.string().nonempty("Invalid location"),
    parish: z.literal(["st. george's", "hamilton parish", "smiths", "st. david's", "pembroke", "devonshire", "sandys", "warwick", "southampton"]),
    latitude: z.number(),
    longitude: z.number(),
})

export const WEEKDAYS = ["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"] as const;
export const MONTHS = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"] as const;
export const FREQUENCY = ["Once", "Weekly", "Biweekly", "Monthly"] as const;
export const PARISHES = ["st. george's", "hamilton parish", "smiths", "st. david's", "pembroke", "devonshire", "sandys", "warwick", "southampton"] as const;
export type Parishes = (typeof PARISHES)[number];

// Validates strictly "YYYY-MM-DD"
const dateOnlySchema = z.string().regex(/^\d{4}-\d{2}-\d{2}$/, {
    message: 'Please select a date.',
});

export const ScheduleSchema = z.object({
    frequency: z.literal(FREQUENCY),
    day: z.number().optional(),
    type: z.literal("schedule").readonly()
});

export const MATERIALS = ["tin", "aluminium", "glass"] as const;
export const STATUS = ["Draft", "Scheduled"] as const;

export type Material = (typeof MATERIALS)[number];
export type Status = (typeof STATUS)[number];

export const RecyclingSchema = z.object({
    type: z.literal("recycling").readonly(),
    quantity: z.number().gte(1),
    volume: z.number().gt(0),
    recycledMaterials: z.record(z.enum(MATERIALS), z.number().gte(0)),
})

export const BookingSchema = z.object({
    // bookingId: z.int(),
    bookingDate: z.union([z.date(), dateOnlySchema]),
    additionalInformation: z.string().max(400),
    location: LocationSchema,
    schedule: ScheduleSchema.nullable(),
    recycling: RecyclingSchema,
    status: z.enum(STATUS).default("Draft")
})

export const BookingOptionalDetailsSchema = z.object({
    additionalInformation: z.string().max(400),
    recycledMaterials: z.record(z.enum(MATERIALS), z.number().gte(0)),
})

export type AddressComponents = {
    longText: string,
    shortText: string,
    types: string[],
    languageCode: string
};

export type Suggestion = {
    placePrediction: {
        placeId: string;
        text: { text: string };
    }
}


export type CardData = { date: Date, active: boolean };

export type Booking = z.infer<typeof BookingSchema>;
export type BookingOptionalDetails = z.infer<typeof BookingOptionalDetailsSchema>;
export type Location = z.infer<typeof LocationSchema>;
export type Schedule = z.infer<typeof ScheduleSchema>;
export type Recycling = z.infer<typeof RecyclingSchema>;

export type BookingResponse<T> = Response<T> & {
    error?: {
        location?: string[] | undefined,
        schedule?: string[] | undefined,
        sizeAndQuantity?: string[] | undefined,
        additionalInformation?: string[] | undefined,
        recycledMaterials?: string[] | undefined,
        status?: string[] | undefined,
        bookingDate?: string[] | undefined
    } | null
}

export type AddressSearchResponse<T> = Response<T> & {
    error?: string
}

export type Response<T> = {
    success: boolean,
    message: string,
    result?: T,
}

export type ResultStatus = {
    success: boolean,
    message: string[]
}

export type ValidationResponse = {
    isValid: boolean,
    errors?: BookingResponse<string>
}

export interface IBookingService {
    backendUrl: string
    validateBooking(booking: Booking): ValidationResponse
    getBooking(): Promise<BookingResponse<Booking>>
    saveBooking(booking: Booking): Promise<BookingResponse<string>>
    saveOptionalDetails(optionalDetails: BookingOptionalDetails): Promise<BookingResponse<string>>
    updateStatus(): Promise<BookingResponse<string>>
    parseBooking(booking: Booking): Booking
    hasBookingChanged(b1: Booking, b2: Booking): boolean
};

export interface IAddressSuggestionService {
    googleApiKey: string
    getAddressSuggestions(search: string): Promise<AddressSearchResponse<Suggestion[]>>
    selectPlace(placeId: string): Promise<AddressSearchResponse<Location>>
    getParish(addressComponents: AddressComponents[]): string
};



