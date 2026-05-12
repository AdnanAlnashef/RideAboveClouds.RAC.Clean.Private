using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.AreaDtos;

namespace RideAboveClouds.RAC.Application.Validations.AreaValidation
{
    public class UpdateAreaValidator : AbstractValidator<AreaDto>
    {
        public UpdateAreaValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(20).WithMessage("Maximum length for Name is 20 char.")
                .MinimumLength(4).WithMessage("Minimum lenght is for Name 4 char.");

            RuleFor(x => x.GovernorateId)
                .GreaterThan(0).WithMessage("GovernorateId must be valid");
        }
    }
}
