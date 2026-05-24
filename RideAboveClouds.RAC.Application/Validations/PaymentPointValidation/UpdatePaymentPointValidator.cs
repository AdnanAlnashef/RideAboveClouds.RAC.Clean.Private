using FluentValidation;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.PaymentPointDtos;

namespace RideAboveClouds.RAC.Application.Validations.PaymentPointValidation
{
    public class UpdatePaymentPointValidator : AbstractValidator<UpdatePaymentPointDto>
    {
        private readonly IPaymentPointRepository _paymentPointRepository;
        private readonly IUserServiceIdentity _userServiceIdentity;

        public UpdatePaymentPointValidator(IPaymentPointRepository paymentPointRepository, IUserServiceIdentity userServiceIdentity)
        {
            _paymentPointRepository = paymentPointRepository;
            _userServiceIdentity = userServiceIdentity;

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
                .MaximumLength(20)
                .WithMessage("Phone number is too long.")
                .MustAsync(PhoneNumberIsExist).WithMessage("Phone number was exists.");

            RuleFor(x => x.CommissionRate)
                .NotEmpty().WithMessage("Commission rate is required.")
                .InclusiveBetween(0, 100)
                .WithMessage("Commission rate must be between 0 and 100.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Address is required.")
                .MaximumLength(250)
                .WithMessage("Address is too long.");

            RuleFor(x => x.ChashPointName)
                .NotEmpty().WithMessage("Payment Point Name is required.")
                .MaximumLength(50).WithMessage("The Maximum Length for payment point name is 50")
                .MinimumLength(4).WithMessage("The Minimum Length for payment point name is 4")
                .MustAsync(NameIsExist).WithMessage("Name was exists.");

            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("FirstName is required.")
                .MaximumLength(20).WithMessage("Maximum length for firstName is 20 char.")
                .MinimumLength(4).WithMessage("Minimum lenght is for firstName 4 char.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("LastName is required.")
                .MaximumLength(20).WithMessage("Maximum length for lastName is 20 char.")
                .MinimumLength(4).WithMessage("Minimum lenght is for lastName 4 char.");

            RuleFor(x => x.DisplayName)
                .NotEmpty().WithMessage("Display Name is required.")
                .MaximumLength(25).WithMessage("Maximum length for displayName is 20 char.")
                .MinimumLength(4).WithMessage("Minimum lenght is for displayName 4 char.")
                .MustAsync(DisplayNameIsExist).WithMessage("Display Name was exists.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .Must(x => x.Contains("@rac.com")).WithMessage("The email must be similar to test@rac.com")
                .MustAsync(EmailIsExist).WithMessage("Email was exists.");

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("UserName is required.")
                .MaximumLength(50).WithMessage("Username must be 50 char or less.")
                .MinimumLength(4).WithMessage("Minimum lenght is for username 4 char.")
                .MustAsync(UserNameIsExist).WithMessage("User Name was exists.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(8).WithMessage("The minimum number of characters for the password must be 8");

            RuleFor(x => x.NationalId)
                .NotEmpty().WithMessage("National Id is required.")
                .Length(11).WithMessage("National Id must be 11 char")
                .MustAsync(NationalIsExist).WithMessage("National Id was exists.");

            RuleFor(x => x.GovernorateId)
                .NotEmpty().WithMessage("Gevernorate is required.");

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required.")
                .GreaterThan(0).WithMessage("Id must be greater than 0.");
        }


        private async Task<bool> NationalIsExist(UpdatePaymentPointDto dto, string nationalId, CancellationToken token)
        {
            var users = await _userServiceIdentity.GetUsersAsync();
            return users.Any(u => u.NationalId == nationalId && u.Id != dto.Id) == false;
        }

        private async Task<bool> UserNameIsExist(UpdatePaymentPointDto dto, string userName, CancellationToken token)
        {
            var users = await _userServiceIdentity.GetUsersAsync();
            return users.Any(u => u.UserName.ToLower() == userName.ToLower() && u.Id != dto.Id) == false;
        }

        private async Task<bool> EmailIsExist(UpdatePaymentPointDto dto, string email, CancellationToken token)
        {
            var users = await _userServiceIdentity.GetUsersAsync();
            return users.Any(u => u.Email.ToLower() == email.ToLower() && u.Id != dto.Id) == false;
        }

        private async Task<bool> DisplayNameIsExist(UpdatePaymentPointDto dto, string displayName, CancellationToken token)
        {
            var users = await _userServiceIdentity.GetUsersAsync();
            return users.Any(u => u.DisplayName.ToLower() == displayName.ToLower() && u.Id != dto.Id) == false;
        }

        private async Task<bool> NameIsExist(UpdatePaymentPointDto dto, string name, CancellationToken token)
        {
            var points = await _paymentPointRepository.GetAllAsync();
            return points.Any(u => u.ChashPointName.ToLower() == name.ToLower() && u.Id != dto.Id) == false;
        }

        private async Task<bool> PhoneNumberIsExist(UpdatePaymentPointDto dto, string number, CancellationToken token)
        {
            var points = await _paymentPointRepository.GetAllAsync();
            return points.Any(u => u.PhoneNumber == number && u.Id != dto.Id) == false;
        }
    }
}
