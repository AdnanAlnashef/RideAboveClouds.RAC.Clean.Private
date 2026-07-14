using FluentValidation;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.ShopeDtos;

namespace RideAboveClouds.RAC.Application.Validations.ShopeValidation
{
    public class CreateShopeDtoValidator : AbstractValidator<CreateShopeDto>
    {
        private readonly IShopeRepository _shopeRepository;

        public CreateShopeDtoValidator(IShopeRepository shopeRepository)
        {
            _shopeRepository = shopeRepository;

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.")
                .MinimumLength(4).WithMessage("Name must be at least 4 characters long.")
                .MustAsync(NameIsExist).WithMessage("Name already exists.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .Must(x => x.Contains("@rac.com")).WithMessage("The email must be similar to test@rac.com")
                .MustAsync(EmailIsExist).WithMessage("Email was exists.");

            RuleFor(x => x.AreaId)
                .NotEmpty().WithMessage("AreaId is required.")
                .GreaterThan(0).WithMessage("AreaId must be greater than 0.");

            RuleFor(x => x.Latitude)
                .NotEmpty().WithMessage("Latitude is required.")
                .InclusiveBetween(-90, 90)
                .WithMessage("Latitude must be between -90 and 90.");

            RuleFor(x => x.Longitude)
                .NotEmpty().WithMessage("Longitude is required.")
                .InclusiveBetween(-180, 180)
                .WithMessage("Longitude must be between -180 and 180.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .MaximumLength(20).WithMessage("Phone number is too long.")
                .MinimumLength(8).WithMessage("Phone number must be at least 8 digits long.")
                .Matches(@"^[0-9]+$").WithMessage("Phone number must contain only digits (0-9).")
                .MustAsync(PhoneNumberIsExist).WithMessage("Phone number already exists.");
        }

        private async Task<bool> EmailIsExist(string email, CancellationToken token)
        {
            var shopes = await _shopeRepository.GetAllAsync();
            return shopes.Any(s => s.Email == email) == false;
        }

        private async Task<bool> PhoneNumberIsExist(string number, CancellationToken token)
        {
            var shopes = await _shopeRepository.GetAllAsync();
            return shopes.Any(s => s.PhoneNumber == number) == false;
        }

        private async Task<bool> NameIsExist(string name, CancellationToken token)
        {
            var shopes = await _shopeRepository.GetAllAsync();
            return shopes.Any(s => s.Name.ToLower() == name.ToLower()) == false;
        }
    }
}
