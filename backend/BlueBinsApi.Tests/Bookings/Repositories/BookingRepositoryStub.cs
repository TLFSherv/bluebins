using Application.Dtos;

public class BookingRepositoryStub : IBookingRepository
{
    public Task<int> AddOptionalDataToBooking(string userId, BookingOptionalDataRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<int> CreateOrUpdateBooking(string userId, BookingRequest bookingRequest)
    {
        return Task.FromResult(1);
    }

    public Task<BookingView?> GetBooking(string userId)
    {
        Dictionary<Material, int> recycledMaterials = new()
        {
            [Material.tin] = 5,
            [Material.aluminium] = 2,
            [Material.glass] = 7
        };
        var booking = new BookingView()
        {
            Status = BookingStatus.Scheduled,
            BookingDate = new DateOnly(2026, 8, 20),
            Schedule = new() { Frequency = Frequency.Weekly },
            DateCreated = DateTime.Today,
            Location = new() { MapsId = "test", Address = "test_address", Parish = "test_parish", Postcode = "test_postcode", Latitude = 0, Longitude = 0 },
            Recycling = new() { BookingId = 1, Quantity = 2, Volume = 2, RecycledMaterials = recycledMaterials }
        };
        return Task.FromResult<BookingView?>(booking);
    }

    public Task<BookingView?> GetBookingById(string userId, int bookingId)
    {
        if (bookingId == 1)
        {
            return GetBooking(userId);
        }
        return Task.FromResult<BookingView?>(null);
    }

    public Task<int> UpdateBookingStatus(string userId)
    {
        throw new NotImplementedException();
    }
}