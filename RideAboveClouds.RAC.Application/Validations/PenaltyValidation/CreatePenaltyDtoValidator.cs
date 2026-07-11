using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.PenaltyDtos;

namespace RideAboveClouds.RAC.Application.Validations.PenaltyValidation
{
    public class CreatePenaltyDtoValidator : AbstractValidator<CreatePenaltyDto>
    {
        public CreatePenaltyDtoValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required.")
                .GreaterThan(0).WithMessage("UserId must be greater than 0.");

            RuleFor(x => x.PenaltyType)
                .IsInEnum().WithMessage("PenaltyType must be a valid enum value.");
        }
    }
}
