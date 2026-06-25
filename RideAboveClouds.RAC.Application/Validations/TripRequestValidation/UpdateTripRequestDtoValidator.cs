using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.TripRequestDtos;

namespace RideAboveClouds.RAC.Application.Validations.TripRequestValidation
{
    public class UpdateTripRequestDtoValidator : AbstractValidator<UpdateTripRequestDto>
    {
        public UpdateTripRequestDtoValidator()
        {
            RuleFor(x => x.ReasonForReject)
                .MaximumLength(140).WithMessage("Maximum Length for reason for reject is 140.");

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required.")
                .GreaterThan(0).WithMessage("Id must be greater than 0.");

            RuleFor(x => x.AdminId)
                .NotEmpty().WithMessage("AdminId is required.")
                .GreaterThan(0).WithMessage("AdminId must be greater than 0.");

            RuleFor(x => x.TripId)
                .NotEmpty().WithMessage("TripId is required.")
                .GreaterThan(0).WithMessage("TripId must be greater than 0.");
        }
    }
}
