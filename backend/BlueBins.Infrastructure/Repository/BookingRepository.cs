namespace Infrastructure.Repository;

using Application.Dtos;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

public class BookingRepository : IBookingRepository
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    public BookingRepository(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    public async Task<BookingView?> GetBooking(string userId)
    {
        // Two scenarios: 
        // 1. User has an active booking and in that case just return it
        // 2. User doesn't have an active booking so return new booking object with default data

        // 1. Return users active booking
        Booking? booking = await _context.Bookings
        .Include(x => x.Location)
        .Include(x => x.Schedule)
        .Include(x => x.Recycling)
        .ThenInclude(x => x.RecycledMaterials)
        .AsNoTracking()
        .FirstOrDefaultAsync(x => x.UserProfileId == userId &&
        (x.Status == BookingStatus.Scheduled ||
        x.Status == BookingStatus.Draft));

        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        if (booking != null)
        {
            // // If a draft bookings booking date has passed, set the booking date to tomorrow
            // if (booking.Status == BookingStatus.Draft &&
            // booking.BookingDate <= today &&
            // booking.Schedule == null)
            // {
            //     booking.BookingDate = today.AddDays(1);
            // }
            return _mapper.Map<BookingView>(booking);
        }

        // 2. Return new booking with users default data
        UserProfile userProfile = await _context.UserProfiles
        .Include(x => x.Location)
        .Include(x => x.Schedule)
        .Include(x => x.Recycling)
        .AsNoTracking()
        .SingleAsync(x => x.Id == userId);

        return new()
        {
            Location = (userProfile.Location != null) ?
                _mapper.Map<LocationView>(userProfile.Location) : new(),
            Schedule = (userProfile.Schedule != null) ?
                _mapper.Map<ScheduleView>(userProfile.Schedule) : new(),
            BookingDate = today.AddDays(1),
            Recycling = (userProfile.Recycling != null) ?
                _mapper.Map<RecyclingView>(userProfile.Recycling) : new(),
            Status = BookingStatus.Draft
        };
    }

    public async Task<BookingView?> GetBookingById(string userId, int bookingId)
    {
        var booking = await _context.Bookings
        .Include(x => x.Location)
        .Include(x => x.Schedule)
        .Include(x => x.Recycling)
        .ThenInclude(x => x.RecycledMaterials)
        .AsNoTracking()
        .SingleOrDefaultAsync(x => x.UserProfileId == userId && x.Id == bookingId);

        return (booking != null) ?
        _mapper.Map<BookingView>(booking) : null;
    }
    private async Task<int> GetActiveBookingId(string userId)
    {
        return await _context.Bookings
        .Where(x => x.UserProfileId == userId &&
        x.Status == BookingStatus.Scheduled)
        .Select(x => x.Id).SingleOrDefaultAsync();
    }

    public async Task<int> CreateOrUpdateBooking(string userId, BookingRequest bookingRequest)
    {
        // Map the request
        Location newLocation = _mapper.Map<Location>(bookingRequest.Location);
        Recycling newRecycling = _mapper.Map<Recycling>(bookingRequest.Recycling);
        Schedule? newSchedule = (bookingRequest.Schedule != null) ?
         new(bookingRequest.Schedule.Frequency, bookingRequest.BookingDate) : null;

        Booking newBooking = new Booking(bookingRequest.BookingDate, newLocation, newSchedule)
        {
            UserProfileId = userId,
            Recycling = newRecycling
        };

        // Check for current active booking
        Booking? currBooking = null;
        int bookingId = await GetActiveBookingId(userId);

        if (bookingId != 0)
        {
            // Get existing booking and its relationships
            currBooking = await _context.Bookings
            .Include(x => x.Location)
            .Include(x => x.Schedule)
            .Include(x => x.Recycling)
            .SingleAsync(x => x.Id == bookingId);
            // Replace recycling data, but not recycled materials
            currBooking.Recycling.Quantity = newBooking.Recycling.Quantity;
            currBooking.Recycling.Volume = newBooking.Recycling.Volume;
        }
        // If currBooking is not null update it
        // else proceed to create new booking
        var booking = currBooking ?? newBooking;

        // Check if the location and schedule already exist
        var foundLocation = await _context.Locations
        .FirstOrDefaultAsync(x => x.Address == newBooking.Location.Address);

        booking.ChangeDateAndLocation(newBooking.BookingDate,
        foundLocation ?? newBooking.Location);


        if (newBooking.Schedule == null)
        {
            // Need this line in case booking is currBooking
            booking.Schedule = null;
        }
        else
        {
            Schedule? foundSchedule;
            if (bookingRequest.Schedule?.Frequency == Frequency.Monthly)
            {
                foundSchedule = await _context.Schedules
                .FirstOrDefaultAsync(x =>
                x.Frequency == Frequency.Monthly &&
                x.Day == newBooking.Schedule.Day);
            }
            else
            {
                foundSchedule = await _context.Schedules
                .FirstOrDefaultAsync(x =>
                x.Frequency == newBooking.Schedule.Frequency &&
                x.Day == newBooking.Schedule.Day);
            }

            booking.Schedule = foundSchedule ?? newBooking.Schedule;
        }

        // If we're adding a new booking add the booking to change tracker
        if (currBooking == null)
        {
            _context.Add(booking);
        }

        // Change users default preferences
        var user = await _context
        .UserProfiles
        .Include(x => x.Location)
        .Include(x => x.Schedule)
        .Include(x => x.Recycling)
        .SingleAsync(x => x.Id == userId);

        // A user either has a schedule or they don't
        if (booking.Schedule != null)
        {
            user.Schedule = booking.Schedule;
        }
        if (bookingRequest.Location.MakeDefault)
        {
            user.Location = booking.Location;
        }
        if (bookingRequest.Recycling.MakeDefault)
        {
            user.Recycling = booking.Recycling;
        }
        await _context.SaveChangesAsync();
        return booking.Id;
    }

    public async Task<int> AddOptionalDataToBooking(string userId, OptionalDataBookingRequest request)
    {
        var bookingId = await GetActiveBookingId(userId);
        if (bookingId == 0) return 0;

        var booking = await _context.Bookings
        .Include(x => x.Recycling)
        .ThenInclude(x => x.RecycledMaterials)
        .Where(x => x.Id == bookingId)
        .SingleAsync();

        booking.AdditionalInformation = request.AdditionalInformation;
        booking.Recycling.RecycledMaterials = request.RecycledMaterials;
        await _context.SaveChangesAsync();
        return bookingId;
    }
}