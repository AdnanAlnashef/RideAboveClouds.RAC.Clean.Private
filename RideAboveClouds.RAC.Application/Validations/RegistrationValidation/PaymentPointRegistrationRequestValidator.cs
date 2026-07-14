using System;
using FluentValidation;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.Models.Identity;

namespace RideAboveClouds.RAC.Application.Validations.RegistrationValidation
{
    public class PaymentPointRegistrationRequestValidator : AbstractValidator<PaymentPointRegistrationRequest>
    {
        private readonly IPaymentPointRepository _paymentPointRepository;

        public PaymentPointRegistrationRequestValidator(IPaymentPointRepository paymentPointRepository)
        {
            _paymentPointRepository = paymentPointRepository;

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
                .Matches(@"^[0-9]+$")
                .WithMessage("Phone number must contain only digits (0-9).")
                .MustAsync(PhoneNumberIsExist)
                .WithMessage("Phone number already exists.");

            RuleFor(x => x.CommissionRate)
                .NotEmpty().WithMessage("Commission rate is required.")
                .InclusiveBetween(0, 100)
                .WithMessage("Commission rate must be between 0 and 100.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Address is required.")
                .MaximumLength(250)
                .WithMessage("Address is too long.");
        }

        private async Task<bool> PhoneNumberIsExist(string number, CancellationToken token)
        {
            var points = await _paymentPointRepository.GetAllAsync();
            return points.Any(c => c.PhoneNumber.ToLower() == number.ToLower()) == false;
        }
    }
}