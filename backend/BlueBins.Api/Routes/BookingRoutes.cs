using System.Security.Claims;
using Application.Dtos;
using Microsoft.AspNetCore.Mvc;

public static class BookingRoutes
{
    public static IApplicationBuilder AddBookingRoutes(this IApplicationBuilder builder)
    {
        return builder.UseEndpoints(endpoints =>
        {
            var bookingApi = endpoints.MapGroup("/api/booking")
            .RequireAuthorization()
            .AddEndpointFilterFactory(BookingFilters.ValidateFactory)
            .AddEndpointFilterFactory(BookingFilters.LoggingFactory);

            // Get users active booking or booking template
            bookingApi.MapGet("/", async (HttpContext context, [FromServices] IBookingRepository repository) =>
            {
                var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                {
                    return Results.Unauthorized();
                }

                var result = await repository.GetBooking(userId);

                if (result is null)
                {
                    return Results.NotFound();
                }
                return Results.Ok(result);
            }).WithName("GetBooking");

            bookingApi.MapGet("/{id}", async (HttpContext context, [FromRoute] int id, [FromServices] IBookingRepository repository) =>
            {
                var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                {
                    return Results.Unauthorized();
                }

                var result = await repository.GetBookingById(userId, id);

                if (result is null)
                {
                    return Results.NotFound();
                }
                return Results.Ok(result);
            }).WithName("GetBookingById");

            // Create a new booking
            bookingApi.MapPost("/", async ([FromBody] BookingRequest request, HttpContext context, [FromServices] IBookingRepository repository) =>
            {
                var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                {
                    return Results.Unauthorized();
                }

                var result = await repository.CreateOrUpdateBooking(userId, request);

                if (result == 0)
                {
                    return Results.NotFound();
                }
                return Results.CreatedAtRoute("GetBookingById", routeValues: new { id = result }, value: result);
            }).WithName("CreateOrUpdateBooking");

            // Add optional data to booking
            bookingApi.MapPost("/optionalDetails", async ([FromBody] BookingOptionalDataRequest request, HttpContext context, [FromServices] IBookingRepository respository) =>
            {
                var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                {
                    return Results.Unauthorized();
                }
                var result = await respository.AddOptionalDataToBooking(userId, request);
                if (result == 0)
                {
                    return Results.NotFound();
                }
                return Results.Created();
            });
            // Add optional data to booking
            bookingApi.MapPut("/status", async (HttpContext context, [FromServices] IBookingRepository respository) =>
            {
                var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                {
                    return Results.Unauthorized();
                }
                var result = await respository.UpdateBookingStatus(userId);
                if (result == 0)
                {
                    return Results.NotFound();
                }
                return Results.Ok();
            });
        });

    }
}