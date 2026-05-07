using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.ShopePackagePlanDtos;

namespace RideAboveClouds.RAC.Application.Validations.ShopePackagePlanValidation
{
    public class CreateShopePackagePlanDtoValidator : AbstractValidator<CreateShopePackagePlanDto>
    {
        public CreateShopePackagePlanDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(50).WithMessage("Name must be 50 char or less.")
                .MinimumLength(4).WithMessage("Name muset be 4 char or more.");

            RuleFor(x => x.DurationInDays)
                .NotEmpty().WithMessage("Duration in days is required.")
                .InclusiveBetween(30, 90).WithMessage("Duration must be between 30 and 90");

            RuleFor(x => x.Price)
                .NotEmpty().WithMessage("Price is required.");

            RuleFor(x => x.IsActive)
                .NotEmpty().WithMessage("Is Active is required.");
        }
    }
}
