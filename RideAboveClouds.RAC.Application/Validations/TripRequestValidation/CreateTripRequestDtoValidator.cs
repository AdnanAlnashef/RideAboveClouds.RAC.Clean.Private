using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.TripRequestDtos;

namespace RideAboveClouds.RAC.Application.Validations.TripRequestValidation
{
    public class CreateTripRequestDtoValidator : AbstractValidator<CreateTripRequestDto>
    {
        public CreateTripRequestDtoValidator()
        {
            RuleFor(x => x.AdminId).GreaterThan(0);
            RuleFor(x => x.TripId).GreaterThan(0);
        }
    }
}
