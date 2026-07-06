using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.BanRiderRequestDtos;

namespace RideAboveClouds.RAC.Application.Validations.BanRiderRequestValidations
{
    public class UpdateBanRiderRequestValidator : AbstractValidator<UpdateBanRiderRequestDto>
    {
        public UpdateBanRiderRequestValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(x => x.ReasonForReject)
                .NotEmpty().WithMessage("{PropertyName} is required when status is false.")
                .When(x => x.Status == false);
        }
    }
}
