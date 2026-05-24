using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Models.Identity;

namespace RideAboveClouds.RAC.Application.Validations.RegistrationValidation
{
    public class BaseRegistrationRequestValidator : AbstractValidator<BaseRegistrationRequest>
    {
        private readonly IUserServiceIdentity _userServiceIdentity;

        public BaseRegistrationRequestValidator(IUserServiceIdentity userServiceIdentity)
        {
            _userServiceIdentity = userServiceIdentity;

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
        }

        private async Task<bool> NationalIsExist(string nationalId, CancellationToken token)
        {
            var users = await _userServiceIdentity.GetUsersAsync();
            return users.Any(u => u.NationalId == nationalId) == false;
        }

        private async Task<bool> UserNameIsExist(string userName, CancellationToken token)
        {
            var users = await _userServiceIdentity.GetUsersAsync();
            return users.Any(u => u.UserName == userName) == false;
        }

        private async Task<bool> EmailIsExist(string email, CancellationToken token)
        {
            var users = await _userServiceIdentity.GetUsersAsync();
            return users.Any(u => u.Email == email) == false;
        }

        private async Task<bool> DisplayNameIsExist(string displayName, CancellationToken token)
        {
            var users = await _userServiceIdentity.GetUsersAsync();
            return users.Any(u => u.DisplayName == displayName) == false;
        }
    }
}
