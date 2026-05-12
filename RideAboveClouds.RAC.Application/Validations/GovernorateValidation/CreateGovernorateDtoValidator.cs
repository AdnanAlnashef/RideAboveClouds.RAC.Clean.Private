using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.GovernorateDots;

namespace RideAboveClouds.RAC.Application.Validations.GovernorateValidation
{
    public class CreateGovernorateDtoValidator : AbstractValidator<CreateGovernorateDto>
    {
        public CreateGovernorateDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(20).WithMessage("Maximum length for Name is 20 char.")
                .MinimumLength(4).WithMessage("Minimum lenght is for Name 4 char.");
        }
    }
}
