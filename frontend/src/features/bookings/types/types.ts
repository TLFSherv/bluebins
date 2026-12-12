import { z } from 'zod'

export const LocationSchema = z.object({
    type: z.literal("location").readonly(),
    address: z.string("Not a string").nonoptional("Please enter a address"),
    mapsId: z.string().optional().nullable(),
    parish: z.literal(["st georges", "hamilton parish", "smiths", "st davids", "pembroke", "devonshire", "sandys", "warwick", "somerset"]),
    postcode: z.string().length(4, "Please add a 4 character postcode."),
    distance: z.number().gt(0),
    latitude: z.number(),
    longitude: z.number(),
    isDefault: z.boolean()
})

export const WEEKDAYS = ["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"] as const;
export const MONTHS = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"] as const;
export const FREQUENCY = ["Once", "Weekly", "Biweekly", "Monthly"] as const;

// Validates strictly "YYYY-MM-DD"
const dateOnlySchema = z.string().regex(/^\d{4}-\d{2}-\d{2}$/, {
    message: 'Please select a date.',
});

export const ScheduleSchema = z.object({
    frequency: z.literal(FREQUENCY),
    day: z.number().optional(),
    isDefault: z.boolean(),
    type: z.literal("schedule").readonly()
});

export const MATERIALS = ["tin", "aluminium", "glass"] as const;
export type Material = (typeof MATERIALS)[number];

export const RecyclingSchema = z.object({
    type: z.literal("recycling").readonly(),
    quantity: z.number().gte(1),
    volume: z.number().gt(0),
    recycledMaterials: z.record(z.enum(MATERIALS), z.number().gte(0)),
    isDefault: z.boolean()
})

export const BookingSchema = z.object({
    // bookingId: z.int(),
    bookingDate: z.union([z.date(), dateOnlySchema]),
    additionalInformation: z.string().max(400),
    location: LocationSchema,
    schedule: ScheduleSchema.nullable(),
    recycling: RecyclingSchema
})

export type CardData = { date: Date, active: boolean };

export type Booking = z.infer<typeof BookingSchema>;
export type Location = z.infer<typeof LocationSchema>;
export type Schedule = z.infer<typeof ScheduleSchema>;
export type Recycling = z.infer<typeof RecyclingSchema>;

export type BookingResponse<T> = {
    success: boolean,
    message: string,
    result?: T,
    error?: {
        address?: string[] | undefined,
        date?: string[] | undefined,
        recycling?: string[] | undefined,
        additionalInformation?: string[] | undefined,
        recycledMaterials?: string[] | undefined
    } | null
}

export type ValidationResponse = {
    isValid: boolean,
    errors?: BookingResponse<string>
}

export interface IBookingService {
    backendUrl: string
    validateBooking(booking: Booking): ValidationResponse
    getCurrentBooking(): Promise<BookingResponse<Booking>>
    createUpdateBooking(booking: Booking): Promise<BookingResponse<string>>
    parseBooking(booking: Booking): Booking
    hasBookingChanged(b1: Booking, b2: Booking): boolean
};



