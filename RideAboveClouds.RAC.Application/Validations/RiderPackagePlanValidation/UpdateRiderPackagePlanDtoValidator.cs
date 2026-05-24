using FluentValidation;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.RiderPackagePlanDtos;

namespace RideAboveClouds.RAC.Application.Validations.RiderPackagePlanValidation
{
    public class UpdateRiderPackagePlanDtoValidator : AbstractValidator<UpdateRiderPackagePlanDto>
    {
        private readonly IRiderPackagePlanRepository _RiderPackagePlanRepository;

        public UpdateRiderPackagePlanDtoValidator(IRiderPackagePlanRepository riderPackagePlanRepository)
        {
            _RiderPackagePlanRepository = riderPackagePlanRepository;

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(50).WithMessage("Name must be 50 char or less.")
                .MinimumLength(4).WithMessage("Name muset be 4 char or more.")
                .MustAsync(NameIsExist).WithMessage("Name was exists.");

            RuleFor(x => x.DurationInDays)
                .NotEmpty().WithMessage("Duration in days is required.")
                .InclusiveBetween(30, 90).WithMessage("Duration must be between 30 and 90");

            RuleFor(x => x.Price)
                .NotEmpty().WithMessage("Price is required.");

            RuleFor(x => x.IsActive)
                .NotEmpty().WithMessage("Is Active is required.");

            RuleFor(x => x.TripNumber)
                .NotEmpty().WithMessage("Trip Number is required.")
                .GreaterThan(0).WithMessage("Trip number must be greater than 0.");

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required.")
                .GreaterThan(0).WithMessage("Id must be greater than 0.");
        }

        private async Task<bool> NameIsExist(UpdateRiderPackagePlanDto dto, string name, CancellationToken token)
        {
            var plans = await _RiderPackagePlanRepository.GetAllAsync();
            return plans.Any(p => p.Name.ToLower() == name.ToLower() && p.Id != dto.Id) == false;
        }
    }
}
