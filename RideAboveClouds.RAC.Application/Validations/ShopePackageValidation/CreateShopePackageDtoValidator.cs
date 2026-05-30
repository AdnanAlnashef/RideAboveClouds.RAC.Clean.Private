using FluentValidation;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.ShopePackageDtos;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Validations.ShopePackageValidation
{
    public class CreateShopePackageDtoValidator : AbstractValidator<CreateShopePackageDto>
    {
        private readonly IShopePackageRepository _shopePackageRepository;

        public CreateShopePackageDtoValidator(IShopePackageRepository shopePackageRepository)
        {
            _shopePackageRepository = shopePackageRepository;

            RuleFor(x => x.ShopePachagePlanId)
                .NotEmpty().WithMessage("Shope package plan Id is required.")
                .GreaterThan(0).WithMessage("Shope package plan Id must be greater than 0.");

            RuleFor(x => x.ShopeId)
                .NotEmpty().WithMessage("Shope Id is required.")
                .GreaterThan(0).WithMessage("Shope Id must be greater than 0.")
                .MustAsync(PlanIsExist).WithMessage("Your Shope have an active package plan");
        }

        private async Task<bool> PlanIsExist(int id, CancellationToken token)
        {
            var shopePackages = await _shopePackageRepository.GetAllAsync();
            return shopePackages.Any(s =>
                    s.ShopeId == id &&
                    (
                        s.Status == false ||
                        s.CreatedDate!.Value.AddDays(s.DurationInDays) > DateTime.Now
                    )
                ) == false;
        }
    }
}
