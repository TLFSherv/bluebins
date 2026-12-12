import { useRef, useState } from "react";
import LocationForm from "./components/LocationForm"
import ScheduleForm from "./components/ScheduleForm"
import RecyclingForm from "./components/SizeQuantityForm"
import ReviewForm from "./components/ReviewForm";
import { useBookingHandler } from "./hooks/useBookingHandler";
import { BookingService } from "./services/BookingService"
import { Toaster, toast } from "react-hot-toast";
import type { Booking } from "./types/types";

export default function Booking() {
    const [activeIndex, setActiveIndex] = useState<number>(0);
    const { booking, setInput } = useBookingHandler();
    // Store booking to check if it changed each time user selects done
    const bookingRef = useRef<Booking>(booking);

    const GAP = 4;
    const SCREEN = window.screen.width;
    let itemWidth = Math.round(SCREEN * 0.9);
    // Calculate offset to center the active item relative to the container
    const translateX = -activeIndex * (itemWidth + GAP);

    const saveBooking = async () => {
        setActiveIndex(prev => prev + 1);
        return;

        if (!BookingService.hasBookingChanged(bookingRef.current, booking)) {
            toast.error(`No changes have been made.`);
            return;
        }

        const response = await BookingService.createUpdateBooking(booking);
        if (response.success) {
            toast.success(`Booking created successfully! ID: ${response.result}`);
            bookingRef.current = booking;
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

    const updateBookingStatus = () => {

    }

    const bookingComponents: { form: React.JSX.Element, submitHandler: () => void }[] = [
        {
            form: <LocationForm input={booking.location} setInput={setInput} />,
            submitHandler: () => setActiveIndex(prev => prev + 1)
        },
        {
            form: <RecyclingForm input={booking.recycling} setInput={setInput} />,
            submitHandler: () => setActiveIndex(prev => prev + 1)
        },
        {
            form: < ScheduleForm input={booking} setInput={setInput} />,
            submitHandler: saveBooking
        },
        {
            form: <ReviewForm input={booking} setInput={setInput} />,
            submitHandler: updateBookingStatus
        }
    ];
    const COUNT = bookingComponents.length;

    return (
        <div className="flex-1 flex flex-col items-center justify-center h-full w-full mx-auto">
            {activeIndex < (COUNT - 1) && <div style={{ width: (activeIndex + 1) / COUNT * itemWidth }}
                className="w-1/2 h-2 bg-linear-to-r from-indigo-500 from-10% via-sky-500 via-30% to-emerald-500 to-90% rounded-lg" />}
            <div onClick={() => toast.dismiss("validation")}>
                <Toaster position="top-center" containerStyle={{ top: 100, fontSize: 12 }} />
            </div>
            <div className="overflow-hidden w-full mx-auto mt-8">
                <div className="flex transition-transform" style={{ transform: `translateX(${translateX}px)`, gap: `${GAP}px` }}>
                    {bookingComponents.map((component, i) => (
                        <div key={i} style={{ width: `${itemWidth}px`, height: "356px" }} className="mx-2 object-cover shrink-0 border-2 border-[#2496FA] rounded-xl px-2 pt-4 pb-2 space-y-6">
                            {component.form}
                            {(activeIndex == i) && <NavigationButtons
                                setActiveIndex={setActiveIndex}
                                activeIndex={activeIndex}
                                actionHandler={component.submitHandler} />}
                        </div>
                    ))}
                </div>
            </div>
        </div >
    );
}

function NavigationButtons({ activeIndex, setActiveIndex, actionHandler }:
    {
        activeIndex: number,
        setActiveIndex: React.Dispatch<React.SetStateAction<number>>,
        actionHandler: () => void
    }) {
    var isFirstComponent = activeIndex == 0;
    var secondButtonText = ["Next", "Next", "Save", "Book",];

    return (
        <div className="flex flex-row items-center gap-4 justify-center">
            {!isFirstComponent &&
                <button className="btn" type="button" onClick={() => setActiveIndex(prev => prev - 1)}>
                    Back
                </button>}
            <button className="btn" type="button" onClick={actionHandler}>
                {secondButtonText[activeIndex]}
            </button>
        </div>
    )
}