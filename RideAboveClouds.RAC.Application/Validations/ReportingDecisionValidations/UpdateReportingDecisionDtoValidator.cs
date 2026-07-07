using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.ReportingDecisionDtos;

namespace RideAboveClouds.RAC.Application.Validations.ReportingDecisionValidations
{
    public class UpdateReportingDecisionDtoValidator : AbstractValidator<UpdateReportingDecisionDto>
    {
        public UpdateReportingDecisionDtoValidator()
        {
            RuleFor(p => p.Id)
                .GreaterThan(0).WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(p => p.Decision)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull()
                .MaximumLength(500).WithMessage("{PropertyName} must not exceed 500 characters.");

            RuleFor(p => p.ReportId)
                .GreaterThan(0).WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(p => p.AdminId)
                .GreaterThan(0).WithMessage("{PropertyName} must be greater than 0.");
        }
    }
}
