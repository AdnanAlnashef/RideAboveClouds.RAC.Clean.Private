using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.SponsorshipRequestDtos;

namespace RideAboveClouds.RAC.Application.Validations.SponsorshipRequestValidation
{
    public class UpdateSponsorshipRequestDtoValidator : AbstractValidator<UpdateSponsorshipRequestDto>
    {
        public UpdateSponsorshipRequestDtoValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required.")
                .GreaterThan(0).WithMessage("Id must be greater than 0.");

            RuleFor(x => x.SponsorshipLevel)
                .IsInEnum().WithMessage("Sponsorship level is invalid.");

            RuleFor(x => x.Cost)
                .GreaterThanOrEqualTo(0).WithMessage("Cost must be greater than or equal to 0.");

            RuleFor(x => x.ReasonForReject)
                .MaximumLength(250).WithMessage("Maximum length for reason for reject is 250.");

            RuleFor(x => x.SponsoringCompanyId)
                .NotEmpty().WithMessage("SponsoringCompanyId is required.")
                .GreaterThan(0).WithMessage("SponsoringCompanyId must be greater than 0.");

            RuleFor(x => x.TripId)
                .NotEmpty().WithMessage("TripId is required.")
                .GreaterThan(0).WithMessage("TripId must be greater than 0.");

            RuleFor(x => x.AdminId)
                .NotEmpty().WithMessage("AdminId is required.")
                .GreaterThan(0).WithMessage("AdminId must be greater than 0.");
        }
    }
}
