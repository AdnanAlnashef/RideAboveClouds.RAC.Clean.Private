using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.TripRequestDtos;

namespace RideAboveClouds.RAC.Application.Validations.TripRequestValidation
{
    public class UpdateTripRequestDtoValidator : AbstractValidator<UpdateTripRequestDto>
    {
        public UpdateTripRequestDtoValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.AdminId).GreaterThan(0);
            RuleFor(x => x.TripId).GreaterThan(0);
        }
    }
}
