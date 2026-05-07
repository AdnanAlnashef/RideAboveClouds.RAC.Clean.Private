using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using RideAboveClouds.RAC.Application.Models.Identity;

namespace RideAboveClouds.RAC.Application.Validations.RegistrationValidation
{
    public class CompanyRegistrationRequestValidator : AbstractValidator<CompanyRegistrationRequest>
    {
        public CompanyRegistrationRequestValidator()
        {
            RuleFor(c => c.CompanyName)
                .NotEmpty().WithMessage("Company Name is required.")
                .MaximumLength(50).WithMessage("Company Name must be 50 char or less.")
                .MinimumLength(4).WithMessage("Minimum lenght is for Company Name 4 char.");

            RuleFor(c => c.OfficialEmail)
                .NotEmpty().WithMessage("Official Email is required.")
                .Must(x => x.Contains("@"));

            RuleFor(c => c.OfficialNumber)
                .NotEmpty().WithMessage("Official number is required.");

            RuleFor(c => c.Address)
                .NotEmpty().WithMessage("Address is required.")
                .MaximumLength(250).WithMessage("Address is too long.")
                .MinimumLength(15).WithMessage("Minimum length is for address 15 char.");

            RuleFor(c => c.TaxNumber)
                .NotEmpty().WithMessage("Tax Number is required.");

            RuleFor(c => c.CommercialRegistrationNumber)
                .NotEmpty().WithMessage("Commercial registration number is required.");
        }
    }
}
