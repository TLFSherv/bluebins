using System.Collections;
using Application.Dtos;
using FluentAssertions.Extensions;

public class GetBookingByIdRepoTestData : IEnumerable<object?[]>
{
    public IEnumerator<object?[]> GetEnumerator()
    {
        BookingView expectedResult = new()
        {
            BookingId = 1,
            Status = BookingStatus.Scheduled,
            BookingDate = new DateOnly(2026, 10, 2),
            DateCreated = DateTime.Today.AsUtc(),
            Location = new()
            {
                MapsId = "test",
                Address = "test_address",
                Parish = "test_parish",
                Postcode = "test_postcode",
            },
            Recycling = new()
            {
                BookingId = 1,
                Quantity = 2,
                Volume = 1.5,
                RecycledMaterials = new()
                {
                    [Material.tin] = 5,
                    [Material.aluminium] = 2,
                    [Material.glass] = 7
                }
            }
        };
        yield return new object[] { 1, expectedResult }; // correct bookingId should return booking
        yield return new object?[] { 2, null }; // incorrect bookingId should return null
        yield return new object?[] { 3, null }; // incorrect bookingId should return null
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

public class CreateOrUpdateBookingTestData : IEnumerable<object?[]>
{
    public IEnumerator<object?[]> GetEnumerator()
    {
        LocationRequest location = new() { MapsId = "test", Address = "test_address", Parish = "new_parish", Postcode = "test_postcode" };
        RecyclingRequest quantity = new()
        {
            Quantity = 2,
            Volume = 1
        };

        ScheduleRequest schedule1 = new() { Frequency = Frequency.Weekly };
        ScheduleRequest schedule2 = new() { Frequency = Frequency.Monthly };
        BookingRequest request1 = new() { BookingDate = new DateOnly(2026, 11, 14), Location = location, Recycling = quantity, Schedule = schedule1 };
        BookingRequest request2 = new() { BookingDate = new DateOnly(2026, 11, 15), Location = location, Recycling = quantity };
        BookingRequest request3 = new() { BookingDate = new DateOnly(2026, 11, 16), Location = location, Recycling = quantity, Schedule = schedule2 };
        yield return new object[] { true, request1 }; // request with no schedule
        yield return new object[] { true, request2 }; // request with existing schedule
        yield return new object[] { true, request3 }; // request with new schedule
        yield return new object[] { false, request1 }; // request with no schedule
        yield return new object[] { false, request2 }; // request with existing schedule
        yield return new object[] { false, request3 }; // request with new schedule
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

public class GetBookingRepoTestData : IEnumerable<object[]>
{
    public IEnumerator<object[]> GetEnumerator()
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        BookingView view1 = new()
        {
            BookingId = 1,
            Status = BookingStatus.Scheduled,
            BookingDate = new DateOnly(2026, 10, 2),
            Location = new()
            {
                MapsId = "test",
                Address = "test_address",
                Parish = "test_parish",
                Postcode = "test_postcode",
            },
            Schedule = new() { Frequency = Frequency.Monthly, Day = 2 },
            Recycling = new()
            {
                BookingId = 1,
                Quantity = 2,
                Volume = 2.5,
                RecycledMaterials = new()
                {
                    [Material.tin] = 6,
                    [Material.aluminium] = 4,
                    [Material.glass] = 5
                }
            },
            DateCreated = DateTime.Today.AsUtc()
        };
        BookingView view2 = new()
        {
            BookingId = 2,
            Status = BookingStatus.Draft,
            BookingDate = today.AddDays(1),
            Location = new()
            {
                MapsId = "test",
                Address = "test_address",
                Parish = "test_parish",
                Postcode = "test_postcode"
            },
            Schedule = new() { Frequency = Frequency.Weekly, Day = (int)today.AddDays(1).DayOfWeek },
            Recycling = new()
            {
                BookingId = 2,
                RecycledMaterials = new()
                {
                    [Material.tin] = 0,
                    [Material.aluminium] = 0,
                    [Material.glass] = 0
                }
            },
            DateCreated = DateTime.Today.AsUtc()
        };
        BookingView view3 = new()
        {
            Status = BookingStatus.Draft,
            BookingDate = today.AddDays(1),
            Location = new(),
            Schedule = new(),
            Recycling = new()
        };
        // User has an active booking
        yield return new object[] { "1", view1 };
        // User just has default data
        yield return new object[] { "2", view2 };
        // user has no booking and no default data
        yield return new object[] { "3", view3 };
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

public class AddOptionalDataToBookingRepoTestData : IEnumerable<object[]>
{
    public IEnumerator<object[]> GetEnumerator()
    {
        BookingOptionalDataRequest optionalBookingData1 = new()
        {
            RecycledMaterials = new()
            {
                [Material.tin] = 8,
                [Material.aluminium] = 6,
                [Material.glass] = 3,
            }
        };
        BookingOptionalDataRequest optionalBookingData2 = new()
        {
            AdditionalInformation = "Additional information",
            RecycledMaterials = new()
            {
                [Material.tin] = 8,
                [Material.aluminium] = 6,
                [Material.glass] = 3,
            }
        };
        yield return new object[] { "123456", optionalBookingData1 };
        yield return new object[] { "123456", optionalBookingData2 };
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

