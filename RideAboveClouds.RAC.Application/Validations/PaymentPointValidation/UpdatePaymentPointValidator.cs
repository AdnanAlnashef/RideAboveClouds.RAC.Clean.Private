
using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.PaymentPointDtos;

namespace RideAboveClouds.RAC.Application.Validations.PaymentPointValidation
{
    public class UpdatePaymentPointValidator : AbstractValidator<UpdatePaymentPointDto>
    {
        public UpdatePaymentPointValidator()
        {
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
                .WithMessage("Phone number is too long.");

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
                .MinimumLength(4).WithMessage("The Minimum Length for payment point name is 4");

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
                .MinimumLength(4).WithMessage("Minimum lenght is for displayName 4 char.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .Must(x => x.Contains("@rac.com")).WithMessage("The email must be similar to test@rac.com");

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("UserName is required.")
                .MaximumLength(50).WithMessage("Username must be 50 char or less.")
                .MinimumLength(4).WithMessage("Minimum lenght is for username 4 char.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(8).WithMessage("The minimum number of characters for the password must be 8");

            RuleFor(x => x.NationalId)
                .NotEmpty().WithMessage("National Id is required.")
                .Length(11).WithMessage("National Id must be 11 char");

            RuleFor(x => x.GovernorateId)
                .NotEmpty().WithMessage("Gevernorate is required.");

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required.")
                .GreaterThan(0).WithMessage("Id must be greater than 0.");
        }
    }
}
