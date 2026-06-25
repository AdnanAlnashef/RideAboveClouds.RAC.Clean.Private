using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.TripRequestDtos;

namespace RideAboveClouds.RAC.Application.Validations.TripRequestValidation
{
    public class CreateTripRequestDtoValidator : AbstractValidator<CreateTripRequestDto>
    {
        public CreateTripRequestDtoValidator()
        {
            RuleFor(x => x.AdminId)
                .NotEmpty().WithMessage("AdminId is required.")
                .GreaterThan(0).WithMessage("AdminId must be greater than 0.");

            RuleFor(x => x.TripId)
                .NotEmpty().WithMessage("TripId is required.")
                .GreaterThan(0).WithMessage("TripId must be greater than 0.");
        }
    }
}
