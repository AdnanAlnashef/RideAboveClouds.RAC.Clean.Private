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
                .NotEmpty().WithMessage("DateTime is required");

            RuleFor(x => x.OrginatorId)
                .GreaterThan(0).WithMessage("OrginatorId must be valid");

            RuleFor(x => x.TrackId)
                .GreaterThan(0).WithMessage("TrackId must be valid");
        }
    }
}
