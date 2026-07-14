using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.TripDtos;

namespace RideAboveClouds.RAC.Application.Validations.TripValidation
{

    public class CreateTripDtoValidator : AbstractValidator<CreateTripDto>
    {
        public CreateTripDtoValidator(bool isCompany = false)
        {
            RuleFor(x => x.RangeRiders)
                .NotEmpty().WithMessage("RangeRiders is required");

            if (!isCompany)
            {
                RuleFor(x => x.Cost)
                    .GreaterThan(0).WithMessage("Cost must be greater than 0");
            }

            RuleFor(x => x.DateTime)
                .NotEmpty().WithMessage("Date and time are required.")
                .GreaterThan(DateTime.Now).WithMessage("The date and time must be later than the current date and time.");

            RuleFor(x => x.OrginatorId)
                .GreaterThan(0).WithMessage("OrginatorId must be valid");

            RuleFor(x => x.TrackId)
                .GreaterThan(0).WithMessage("TrackId must be valid");
        }
    }
}
