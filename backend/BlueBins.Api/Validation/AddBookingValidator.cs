using System.Data;
using Application.Dtos;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
public class AddBookingValidator : AbstractValidator<BookingRequest>
{
    public AddBookingValidator()
    {
        RuleFor(x => x.BookingDate).GreaterThan(DateOnly.FromDateTime(DateTime.Now));

        // validate location
        RuleFor(x => x.Location).NotNull();
        RuleFor(x => x.Location.Address).Cascade(CascadeMode.Stop).NotEmpty().MinimumLength(6).MaximumLength(50);
        RuleFor(x => x.Location.Postcode).Cascade(CascadeMode.Stop).NotEmpty().MinimumLength(3).MaximumLength(8);
        RuleFor(x => x.Location.Parish).NotEmpty();
        // RuleFor(x => x.Location.Latitude).NotEqual(0); // Add tests for validation errors
        // RuleFor(x => x.Location.Longitude).NotEqual(0);

        // validate schedule
        RuleFor(x => x.Schedule)
        .Must(schedule => schedule == null || Enum.IsDefined(schedule.Frequency))
        .WithMessage("Frequency must be weekly, bi-weekly or monthly");

        // validate recycling items
        RuleFor(x => x.Recycling.Quantity).GreaterThan(0);
        RuleFor(x => x.Recycling.Volume).GreaterThan(0);
    }

}