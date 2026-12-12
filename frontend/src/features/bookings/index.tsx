import { useRef, useState } from "react";
import LocationForm from "./components/LocationForm"
import ScheduleForm from "./components/ScheduleForm"
import RecyclingForm from "./components/SizeQuantityForm"
import ReviewForm from "./components/ReviewForm";
import { useBookingHandler } from "./hooks/useBookingHandler";
import { BookingService } from "./services/BookingService"
import { Toaster, toast } from "react-hot-toast";
import type { Status, Booking } from "./types/types";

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
        if (!BookingService.hasBookingChanged(bookingRef.current, booking)) {
            setActiveIndex(prev => prev + 1)
            // toast.error(`No changes have been made.`);
            return;
        }
        console.log(booking);
        const response = await BookingService.saveBooking(booking);
        if (response.success) {
            toast.success(`Booking created successfully! ID: ${response.result}`);
            bookingRef.current = booking;
            setActiveIndex(prev => prev + 1)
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
            if (response.error == null || errors.length == 0) {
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

    const updateBookingStatus = async () => {
        const response = await BookingService.updateStatus();
        if (response.success) {
            var prevStatus = booking.status;
            var newStatus: Status = prevStatus == "Draft" ? "Scheduled" : "Draft";
            if (prevStatus == "Draft") {
                toast.success("Booking successfully scheduled");
            }
            else {
                toast.success("Booking successfully canceled");
            }
            setInput({ ...booking, status: newStatus });
        }
        else {
            toast.error(
                () => (<div className="pl-2 space-y-1 relative">
                    <ul>
                        {response.message}
                    </ul>
                </div>)
                ,
                { id: "validation", duration: Infinity }
            )
        }
    }

    const bookingComponents: { component: React.JSX.Element, actionHandler: () => void }[] = [
        {
            component: <LocationForm input={booking.location} setInput={setInput} />,
            actionHandler: () => setActiveIndex(prev => prev + 1)
        },
        {
            component: <RecyclingForm input={booking.recycling} setInput={setInput} />,
            actionHandler: () => setActiveIndex(prev => prev + 1)
        },
        {
            component: < ScheduleForm input={booking} setInput={setInput} />,
            actionHandler: saveBooking
        },
        {
            component: <ReviewForm input={booking} setInput={setInput} />,
            actionHandler: updateBookingStatus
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
                    {bookingComponents.map((c, i) => (
                        <div key={i} style={{ width: `${itemWidth}px`, height: "356px" }} className="mx-2 object-cover shrink-0 border-2 border-[#2496FA] rounded-xl px-2 pt-4 pb-2 space-y-6">
                            {c.component}
                            {(activeIndex == i) && <NavigationButtons
                                setActiveIndex={setActiveIndex}
                                activeIndex={activeIndex}
                                actionHandler={c.actionHandler}
                                bookingStatus={booking.status} />}
                        </div>
                    ))}
                </div>
            </div>
        </div >
    );
}

function NavigationButtons({ activeIndex, setActiveIndex, actionHandler, bookingStatus }:
    {
        activeIndex: number,
        setActiveIndex: React.Dispatch<React.SetStateAction<number>>,
        actionHandler: () => void,
        bookingStatus: Status
    }) {
    var secondButtonText = ["Next", "Next", "Save", bookingStatus == "Draft" ? "Book" : "Cancel booking",];
    var isFirstComponent = activeIndex == 0;
    var isLastComponent = (secondButtonText.length - 1) == activeIndex;

    return (
        <div className="flex flex-row items-center gap-4 justify-center">
            {!isFirstComponent &&
                <button
                    className="btn" type="button"
                    onClick={() => setActiveIndex(prev => prev - 1)}>
                    Back
                </button>}
            <button
                className={`btn ${isLastComponent ? (bookingStatus == "Scheduled") ? "bg-[#F0662A] focus:ring-[#F0662A]" : "bg-[#3511FB] focus:ring-[#3511FB]" : ""}`}
                type="button"
                onClick={actionHandler}>
                {secondButtonText[activeIndex]}
            </button>
        </div>
    )
}