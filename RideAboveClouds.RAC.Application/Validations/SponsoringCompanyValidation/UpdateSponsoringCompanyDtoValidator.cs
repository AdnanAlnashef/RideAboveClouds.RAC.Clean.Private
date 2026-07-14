using FluentValidation;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.SponsoringCompanyDtos;

namespace RideAboveClouds.RAC.Application.Validations.SponsoringCompanyValidation
{
    public class UpdateSponsoringCompanyDtoValidator : AbstractValidator<UpdateSponsoringCompanyDto>
    {
        private readonly ISponsoringCompanyRepository _companyRepository;

        public UpdateSponsoringCompanyDtoValidator(ISponsoringCompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;

            RuleFor(c => c.CompanyName)
                .NotEmpty().WithMessage("Company Name is required.")
                .MaximumLength(50).WithMessage("Company Name must be 50 char or less.")
                .MinimumLength(4).WithMessage("Minimum lenght is for Company Name 4 char.")
                .MustAsync(NameIsExist).WithMessage("Company Name was Exists.");

            RuleFor(c => c.EmailOfficial)
                .NotEmpty().WithMessage("Official Email is required.")
                .Must(x => x.Contains("@")).WithMessage("Invalid email format.")
                .MustAsync(EmailIsExist).WithMessage("Official Email was exists.");

            RuleFor(c => c.OfficialNumber)
                .NotEmpty().WithMessage("Official number is required.")
                .Matches(@"^[0-9]+$")
                .WithMessage("Official number must contain only digits (0-9).")
                .MustAsync(OfficialNumberIsExist)
                .WithMessage("Official number already exists.");

            RuleFor(c => c.Address)
                .NotEmpty().WithMessage("Address is required.")
                .MaximumLength(250).WithMessage("Address is too long.")
                .MinimumLength(15).WithMessage("Minimum length is for address 15 char.");

            RuleFor(c => c.TaxNumber)
                .NotEmpty().WithMessage("Tax number is required.")
                .Matches(@"^[0-9]+$")
                .WithMessage("Tax number must contain only digits (0-9).");

            RuleFor(c => c.CommercialRegistrationNumber)
                .NotEmpty().WithMessage("Commercial registration number is required.")
                .Matches(@"^[0-9]+$")
                .WithMessage("Commercial registration number must contain only digits (0-9).");
        }

        private async Task<bool> OfficialNumberIsExist(UpdateSponsoringCompanyDto dto, string number, CancellationToken token)
        {
            var companies = await _companyRepository.GetAllAsync();
            return companies.Any(c => c.OfficialNumber == number && c.Id != dto.Id) == false;
        }

        private async Task<bool> EmailIsExist(UpdateSponsoringCompanyDto dto, string email, CancellationToken token)
        {
            var companies = await _companyRepository.GetAllAsync();
            return companies.Any(c => c.EmailOfficial.ToLower() == email.ToLower() && c.Id != dto.Id) == false;
        }

        private async Task<bool> NameIsExist(UpdateSponsoringCompanyDto dto, string name, CancellationToken token)
        {
            var companies = await _companyRepository.GetAllAsync();
            return companies.Any(c => c.CompanyName.ToLower() == name.ToLower() && c.Id != dto.Id) == false;
        }
    }
}