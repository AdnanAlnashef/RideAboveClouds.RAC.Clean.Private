using FluentValidation;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.AreaDtos;

namespace RideAboveClouds.RAC.Application.Validations.AreaValidation
{
    public class CreateAreaDtoValidator : AbstractValidator<CreateAreaDto>
    {
        private readonly IAreaRepository _areaRepository;

        public CreateAreaDtoValidator(IAreaRepository areaRepository)
        {
            _areaRepository = areaRepository;

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(20).WithMessage("Maximum length for Name is 20 char.")
                .MinimumLength(4).WithMessage("Minimum lenght is for Name 4 char.")
                .MustAsync(NameExists).WithMessage("The name is exeists");

            RuleFor(x => x.GovernorateId)
                .GreaterThan(0).WithMessage("GovernorateId must be valid");
        }

        private async Task<bool> NameExists(string name, CancellationToken cancellationToken)
        {
            var areas = await _areaRepository.GetAllAsync();
            return areas.Any(a => a.Name.ToLower() == name.ToLower()) == false;
        }
    }
}
