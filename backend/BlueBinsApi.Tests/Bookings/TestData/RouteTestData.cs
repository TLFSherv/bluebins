using System.Collections;
using System.Net;
using Application.Dtos;
public class CreateOrUpdateBookingRouteTestData : IEnumerable<object[]>
{
    public IEnumerator<object[]> GetEnumerator()
    {
        // var recycledMaterials = new Dictionary<Material, int>()
        // {
        //     {Material.aluminium, 3} ,
        //     {Material.glass, 2},
        //     {Material.tin, 2},
        // };
        BookingRequest request1 = new()
        {
            BookingDate = DateOnly.FromDateTime(DateTime.Today).AddDays(2),
            Location = new() { MapsId = "test", Address = "test_address", Parish = "test_parish", Postcode = "test", Latitude = -36.11m, Longitude = 21.44m },
            Schedule = new() { Frequency = Frequency.Weekly },
            Recycling = new() { Quantity = 2, Volume = 2 }
        };
        BookingRequest request2 = new()
        {
            BookingDate = DateOnly.FromDateTime(DateTime.Today).AddDays(2),
            Schedule = new() { Frequency = Frequency.Biweekly },
            Location = new() { MapsId = "test", Address = "a", Parish = "", Postcode = "test_postcode", Latitude = 0, Longitude = 0 },
            Recycling = new() { Quantity = 2, Volume = 2 }
        };
        yield return new object[] { request1, HttpStatusCode.Created, 1 };
        // Parish in Location is empty should fail validation
        yield return new object[] { request2, HttpStatusCode.BadRequest };
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

public class GetBookingRouteTestData : IEnumerable<object?[]>
{
    public IEnumerator<object?[]> GetEnumerator()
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
        yield return new object[] { 1, booking };
        yield return new object?[] { 2, null }; // invalid booking id, should return bad request status code
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

