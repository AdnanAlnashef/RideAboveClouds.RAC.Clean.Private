using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.ProccesPaymentDtos;

namespace RideAboveClouds.RAC.Application.Validations.ProccesPaymentValidation
{
    public class CreateProccesPaymentDtoValidator : AbstractValidator<CreateProccesPaymentDto>
    {
        public CreateProccesPaymentDtoValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("UserId must be greater than 0.");

            RuleFor(x => x.RefrencesId)
                .NotEmpty().WithMessage("RefrencesId is required.")
                .GreaterThan(0).WithMessage("RefrencesId must be greater than 0.");

            RuleFor(x => x.PaymentPointId)
                .NotEmpty().WithMessage("paymentPointId is required.")
                .GreaterThan(0).WithMessage("paymentPointId must be greater than 0.");

            RuleFor(x => x.PaidValue)
                .NotEmpty().WithMessage("PaidValue is required.")
                .GreaterThan(0).WithMessage("PaidValue must be greater than 0.");

            RuleFor(x => x.ShopeId)
                .GreaterThan(0).WithMessage("ShopeId must be greater than 0.");
        }
    }
}
