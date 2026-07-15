using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.TripDtos;

namespace RideAboveClouds.RAC.Application.Validations.TripValidation
{
   
    public class UpdateTripDtoValidator : AbstractValidator<UpdateTripDto>
    {
        public UpdateTripDtoValidator(bool isCompany = false)
        {
            RuleFor(x => x.Id)
                .GreaterThan(0);

            RuleFor(x => x.RangeRiders)
                .NotEmpty();

            // Cost is only required for non-company (paid) trips.
            // Company trips are free (Cost = 0) and are validated conditionally,
            // mirroring CreateTripDtoValidator.
            if (!isCompany)
            {
                RuleFor(x => x.Cost)
                    .GreaterThan(0);
            }

            RuleFor(x => x.DateTime)
                .NotEmpty();

            // TripType must be present (kept in sync by the service based on originator).
            RuleFor(x => x.TripType)
                .NotEmpty();

            RuleFor(x => x.TrackId)
                .GreaterThan(0);
        }
    }
}
