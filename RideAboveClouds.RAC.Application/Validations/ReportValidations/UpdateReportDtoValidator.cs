using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.ReportDtos;
using RideAboveClouds.RAC.Application.Contracts.Persistence;

namespace RideAboveClouds.RAC.Application.Validations.ReportValidations
{
    public class UpdateReportDtoValidator : AbstractValidator<UpdateReportDto>
    {
        private readonly IReportRepository _reportRepository;

        public UpdateReportDtoValidator(IReportRepository reportRepository)
        {
            _reportRepository = reportRepository;

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .GreaterThan(0).WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(x => x.Text)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull()
                .MaximumLength(500).WithMessage("{PropertyName} must not exceed 500 characters.");

            RuleFor(x => x.ReportType)
                .IsInEnum().WithMessage("{PropertyName} is not valid.");

            RuleFor(x => x.ReportingId)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .GreaterThan(0).WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(x => x.ReportedId)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .GreaterThan(0).WithMessage("{PropertyName} must be greater than 0.");
        }
    }
}
