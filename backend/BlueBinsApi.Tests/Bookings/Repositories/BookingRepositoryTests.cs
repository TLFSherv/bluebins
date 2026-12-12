using Application.Dtos;
using AutoMapper;
using FluentAssertions;
using FluentAssertions.Extensions;
using Infrastructure.Repository;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

public class RepositoryTests : IntegrationTestBase
{
    private readonly IMapper _mapper;
    public RepositoryTests(WebApplicationFactory<Program> fixture) : base(fixture)
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<BookingProfile>();
        }, NullLoggerFactory.Instance);

        _mapper = config.CreateMapper();

    }

    [Theory]
    [ClassData(typeof(GetBookingByIdRepoTestData))]
    public async Task GetBookingById(int bookingId, BookingView? expectedResult)
    {
        // Arrange
        context.Database.EnsureCreated();
        UserProfile user = new UserProfile { Id = "123456" };
        Location location = new()
        {
            Id = 1,
            MapsId = "test",
            Address = "test_address",
            Parish = "test_parish",
            Postcode = "test_postcode",
        };

        Recycling recycling = new()
        {
            Id = 1,
            Quantity = 2,
            Volume = 1.5,
            RecycledMaterials = new List<RecycledMaterial>
                {
                    new() {RecyclingId=1, Material=Material.tin, Quantity = 5},
                    new() {RecyclingId=1, Material=Material.aluminium, Quantity = 2},
                    new() {RecyclingId=1, Material=Material.glass, Quantity = 7},
                }
        };
        Booking booking = new(new DateOnly(2026, 10, 2), location, null)
        {
            UserProfileId = user.Id,
            Status = BookingStatus.Scheduled,
            Recycling = recycling,
            DateCreated = DateTime.Today.AsUtc()
        };
        context.Add(user);
        context.Add(booking);
        context.SaveChanges();
        var repository = new BookingRepository(context, _mapper);
        // Act
        var result = await repository.GetBookingById(user.Id, bookingId);
        // Assert
        if (expectedResult is not null)
        {
            Assert.IsType<BookingView>(result);
        }
        result.Should().BeEquivalentTo(expectedResult);
    }

    [Theory]
    [ClassData(typeof(CreateOrUpdateBookingTestData))]
    public async Task CreateOrUpdateBooking(bool isCreate, BookingRequest request)
    {
        context.Database.EnsureCreated();
        // Arrange
        UserProfile user = new() { Id = "123456" };
        context.Add(user);
        // Add booking to test update booking logic
        if (!isCreate)
        {
            Location location = new()
            {
                Id = 1,
                MapsId = "test",
                Address = "old_address",
                Parish = "old_parish",
                Postcode = "old_postcode",
            };

            Recycling recycling = new()
            {
                Id = 1,
                Quantity = 2,
                Volume = 1,
            };
            Schedule schedule = new(Frequency.Biweekly, new DateOnly(2026, 11, 20));
            Booking updateBooking = new(new DateOnly(2026, 11, 20), location, schedule)
            {
                UserProfileId = user.Id,
                Status = BookingStatus.Scheduled,
                Recycling = recycling,
                DateCreated = DateTime.Today.AsUtc()
            };
            context.Add(updateBooking);
        }
        context.SaveChanges();
        var repository = new BookingRepository(context, _mapper);

        // Act
        var result = await repository.CreateOrUpdateBooking(user.Id, request);
        Assert.IsType<int>(result);
        var booking = context.Bookings
        .Include(x => x.Location)
        .Include(x => x.Schedule)
        .Include(x => x.Recycling)
        .ThenInclude(x => x.RecycledMaterials)
        .FirstOrDefault(x => x.Id == result);

        Assert.IsType<Booking>(booking);
        // Assert
        Assert.Equal(request.BookingDate, booking.BookingDate);
        Assert.Equal(request.Location.Address, booking.Location!.Address);
        Assert.Equal(request.Schedule?.Frequency, booking.Schedule?.Frequency);
        if (request.Schedule != null)
        {
            Assert.NotEqual(0, booking.Schedule?.Day);
        }
        Assert.Equal(request.Recycling.Quantity, booking.Recycling.Quantity);
    }

    [Theory]
    [ClassData(typeof(GetBookingRepoTestData))]
    public async Task GetBooking(string userId, BookingView expectedResult)
    {
        context.Database.EnsureCreated();
        // Arrange
        UserProfile user1 = new UserProfile { Id = "1" };
        Location location = new()
        {
            Id = 1,
            MapsId = "test",
            Address = "test_address",
            Parish = "test_parish",
            Postcode = "test_postcode",
        };

        Recycling recycling = new()
        {
            Id = 1,
            Quantity = 2,
            Volume = 2.5,
            RecycledMaterials = new List<RecycledMaterial>
                {
                    new() {Material=Material.tin, Quantity = 6},
                    new() {Material=Material.aluminium, Quantity = 4},
                    new() {Material=Material.glass, Quantity = 5},
                }
        };
        Schedule schedule1 = new(Frequency.Monthly, new DateOnly(2026, 10, 2));
        Booking booking1 = new(new DateOnly(2026, 10, 2), location, schedule1)
        {
            UserProfileId = user1.Id,
            Status = BookingStatus.Scheduled,
            Recycling = recycling,
            DateCreated = DateTime.Today.AsUtc()
        };

        UserProfile user2 = new()
        {
            Id = "2",
        };

        DateOnly today = DateOnly.FromDateTime(DateTime.Today);
        Schedule schedule2 = new(Frequency.Weekly, today.AddDays(1));
        Booking booking2 = new(today.AddDays(1), location, schedule2)
        {
            UserProfileId = user2.Id,
            Status = BookingStatus.Draft,
            Recycling = new(),
            DateCreated = DateTime.Today.AsUtc()
        };

        UserProfile user3 = new() { Id = "3" };
        context.AddRange(new List<UserProfile> { user1, user2, user3 });
        context.Add(booking1);
        context.Add(booking2);
        context.SaveChanges();

        // Act
        // Booking repository mock
        var repository = new BookingRepository(context, _mapper);
        var result = await repository.GetBooking(userId);

        // Assert
        result.Should().BeEquivalentTo(expectedResult);
    }

    [Theory]
    [ClassData(typeof(AddOptionalDataToBookingRepoTestData))]
    public async Task AddOptionalDataToBooking(string userId, BookingOptionalDataRequest request)
    {
        // Arrange
        context.Database.EnsureCreated();
        UserProfile user = new UserProfile { Id = "123456" };
        Location location = new()
        {
            Id = 1,
            MapsId = "test",
            Address = "old_address",
            Parish = "old_parish",
            Postcode = "old_postcode",
        };

        Recycling recycling = new()
        {
            Id = 1,
            Quantity = 2,
            Volume = 1,
        };
        Schedule schedule = new(Frequency.Biweekly, new DateOnly(2026, 11, 20));
        Booking booking = new(new DateOnly(2026, 11, 20), location, schedule)
        {
            UserProfileId = user.Id,
            Status = BookingStatus.Scheduled,
            Recycling = recycling,
            DateCreated = DateTime.Today.AsUtc()
        };
        context.Add(user);
        context.Add(booking);
        context.SaveChanges();

        // Act
        var repository = new BookingRepository(context, _mapper);
        var result = await repository.AddOptionalDataToBooking(userId, request);
        // Assert
        Assert.NotEqual(0, result);
        Booking updatedBooking = await context.Bookings
        .Where(x => x.Id == result)
        .Include(x => x.Recycling)
        .ThenInclude(x => x.RecycledMaterials)
        .SingleAsync();

        Assert.Equal(updatedBooking.AdditionalInformation, request.AdditionalInformation);
        var recycledMaterials = request.RecycledMaterials?.Select(x => new RecycledMaterial
        {
            RecyclingId = updatedBooking.Recycling.Id,
            Material = x.Key,
            Quantity = x.Value
        });
        updatedBooking.Recycling.RecycledMaterials.Should().BeEquivalentTo(recycledMaterials);
    }
}