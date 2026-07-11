using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.PenaltyDtos;

namespace RideAboveClouds.RAC.Application.Validations.PenaltyValidation
{
    public class UpdatePenaltyDtoValidator : AbstractValidator<UpdatePenaltyDto>
    {
        public UpdatePenaltyDtoValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required.")
                .GreaterThan(0).WithMessage("UserId must be greater than 0.");

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required.")
                .GreaterThan(0).WithMessage("Id must be greater than 0.");
        }
    }
}
