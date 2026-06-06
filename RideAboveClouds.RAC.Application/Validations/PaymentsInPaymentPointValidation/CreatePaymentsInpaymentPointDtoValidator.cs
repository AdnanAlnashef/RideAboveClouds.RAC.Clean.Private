using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.PaymentsInPaymentPointDtos;

namespace RideAboveClouds.RAC.Application.Validations.PaymentsInPaymentPointValidation
{
    public class CreatePaymentsInpaymentPointDtoValidator : AbstractValidator<CreatePaymentsInPaymentPointDto>
    {
        public CreatePaymentsInpaymentPointDtoValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required.")
                .GreaterThan(0).WithMessage("UserId must be greater than 0.");

            RuleFor(x => x.PaymentPointId)
                .NotEmpty().WithMessage("PaymentPointId is required.")
                .GreaterThan(0).WithMessage("PaymentPointId must be greater than 0.");

            RuleFor(x => x.ConfirmationCode)
                .NotEmpty().WithMessage("ConfirmationCode is required.");
        }
    }
}
