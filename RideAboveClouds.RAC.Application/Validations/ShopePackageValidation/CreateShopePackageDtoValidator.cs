using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.ShopePackageDtos;

namespace RideAboveClouds.RAC.Application.Validations.ShopePackageValidation
{
    public class CreateShopePackageDtoValidator : AbstractValidator<CreateShopePackageDto>
    {
        public CreateShopePackageDtoValidator()
        {
            RuleFor(x => x.ShopePachagePlanId)
                .NotEmpty().WithMessage("Shope package plan Id is required.")
                .GreaterThan(0).WithMessage("Shope package plan Id must be greater than 0.");

            RuleFor(x => x.ShopeId)
                .NotEmpty().WithMessage("Shope Id is required.")
                .GreaterThan(0).WithMessage("Shope Id must be greater than 0.");
        }
    }
}
