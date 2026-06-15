using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.TripReviewDtos;

namespace RideAboveClouds.RAC.Application.Validations.TripReviewValidation
{
    public class CreateTripReviewDtoValidator : AbstractValidator<CreateTripReviewDto>
    {
        public CreateTripReviewDtoValidator()
        {
            RuleFor(x => x.StarsNumber).InclusiveBetween(1, 5);
            RuleFor(x => x.Comment).MaximumLength(1000);
            RuleFor(x => x.SubscriberId).GreaterThan(0);
            RuleFor(x => x.TripId).GreaterThan(0);
        }
    }
}
