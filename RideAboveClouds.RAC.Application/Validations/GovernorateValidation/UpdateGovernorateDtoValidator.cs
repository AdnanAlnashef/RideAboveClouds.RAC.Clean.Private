using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.GovernorateDots;

namespace RideAboveClouds.RAC.Application.Validations.GovernorateValidation
{
    public class UpdateGovernorateDtoValidator : AbstractValidator<GovernorateDto>
    {
        private readonly IGovernorateRepository _governorateRepository;

        public UpdateGovernorateDtoValidator(IGovernorateRepository governorateRepository)
        {
            _governorateRepository = governorateRepository;

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(20).WithMessage("Maximum length for Name is 20 char.")
                .MinimumLength(4).WithMessage("Minimum lenght is for Name 4 char.")
                .MustAsync(NameIsExist).WithMessage("Name was Exists.");
        }

        private async Task<bool> NameIsExist(GovernorateDto dto, string name, CancellationToken token)
        {
            var govs = await _governorateRepository.GetAllAsync();
            return govs.Any(g => g.Name.ToLower() == name.ToLower() && g.Id != dto.Id) == false;
        }
    }
}
