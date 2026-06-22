using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.SupervisorMissionDtos;

namespace RideAboveClouds.RAC.Application.Validations.SupervisorMissionValidation
{
    public class UpdateSupervisorMissionValidator : AbstractValidator<UpdateSuperMissionDto>
    {
        public UpdateSupervisorMissionValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required.")
                .GreaterThan(0).WithMessage("Id must be Greater than 0.");

            RuleFor(x => x.SupervisorId)
                .NotEmpty().WithMessage("SupervisorId is required.")
                .GreaterThan(0).WithMessage("SupervisorId must be Greater than 0.");

            RuleFor(x => x.TripId)
                .NotEmpty().WithMessage("TripId is required.")
                .GreaterThan(0).WithMessage("TripId must be Greater than 0.");

            RuleFor(x => x.ReasonForReject)
                .NotEmpty().WithMessage("Reason For Reject is required.")
                .MaximumLength(100).WithMessage("Maximum Length for Reasor For Reject is 100.");

            RuleFor(x => x.Notes)
                .NotEmpty().WithMessage("Notes is required.")
                .MaximumLength(100).WithMessage("Maximum Length for Notes is 100.");
        }
    }
}
