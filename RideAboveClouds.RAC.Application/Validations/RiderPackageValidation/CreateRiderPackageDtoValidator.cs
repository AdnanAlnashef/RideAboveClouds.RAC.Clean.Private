using FluentValidation;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.RiderPackageDtos;

namespace RideAboveClouds.RAC.Application.Validations.RiderPackageValidation
{
    public class CreateRiderPackageDtoValidator : AbstractValidator<CreateRiderPackageDto>
    {
        private readonly IRiderPackageRepository _riderPackageRepository;

        public CreateRiderPackageDtoValidator(IRiderPackageRepository riderPackageRepository)
        {
            _riderPackageRepository = riderPackageRepository;

            RuleFor(x => x.RiderId)
                .NotEmpty().WithMessage("RiderId is required.")
                .GreaterThan(0).WithMessage("RiderId must be greater than 0.")
                .MustAsync(PlanIsExist).WithMessage("Your Rider have an active package plan");

            RuleFor(x => x.RiderPackagePlanId)
                .NotEmpty().WithMessage("RiderPackagePlanId is required.")
                .GreaterThan(0).WithMessage("RiderPackagePlanId must be greater than 0.");
        }

        private async Task<bool> PlanIsExist(int id, CancellationToken token)
        {
            var shopePackages = await _riderPackageRepository.GetAllAsync();

            return shopePackages.Any(s =>
                    s.RiderId == id &&
                    (
                        s.Status == false ||
                        s.CreatedDate!.Value.AddDays(s.DurationInDays) > DateTime.Now &&
                        s.TripNumber > 0
                    )
                ) == false;
        }
    }
}
