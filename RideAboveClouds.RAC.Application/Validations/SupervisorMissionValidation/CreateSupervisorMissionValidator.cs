using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.SupervisorMissionDtos;

namespace RideAboveClouds.RAC.Application.Validations.SupervisorMissionValidation
{
    public class CreateSupervisorMissionValidator : AbstractValidator<CreateSupervisorMissionDto>
    {
        public CreateSupervisorMissionValidator()
        {
            RuleFor(x => x.SupervisorId)
                .NotEmpty().WithMessage("SupervisorId is required.")
                .GreaterThan(0).WithMessage("SupervisorId must be Greater than 0.");

            RuleFor(x => x.TripId)
                .NotEmpty().WithMessage("TripId is required.")
                .GreaterThan(0).WithMessage("TripId must be Greater than 0.");

            RuleFor(x => x.AdminId)
                .NotEmpty().WithMessage("AdminId is required.")
                .GreaterThan(0).WithMessage("AdminId must be Greater than 0.");

            RuleFor(x => x.Notes)
                .MaximumLength(100).WithMessage("Maximum Length for Notes is 100");
        }
    }
}
