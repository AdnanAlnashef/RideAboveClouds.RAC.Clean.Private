using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.BanRiderRequestDtos;

namespace RideAboveClouds.RAC.Application.Validations.BanRiderRequestValidations
{
    public class CreateBanRiderRequestValidator : AbstractValidator<CreateBanRiderRequestDto>
    {
        public CreateBanRiderRequestValidator()
        {
            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("{PropertyName} is required.")
                .NotNull()
                .MaximumLength(500).WithMessage("{PropertyName} must not exceed 500 characters.");

            RuleFor(x => x.RiderId)
                .GreaterThan(0).WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(x => x.SupervisorId)
                .GreaterThan(0).WithMessage("{PropertyName} must be greater than 0.");
        }
    }
}
