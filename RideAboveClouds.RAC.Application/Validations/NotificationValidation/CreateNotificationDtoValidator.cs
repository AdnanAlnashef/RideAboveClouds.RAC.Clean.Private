using FluentValidation;
using RideAboveClouds.RAC.Application.DTOs.NotificationDtos;

namespace RideAboveClouds.RAC.Application.Validations.NotificationValidation
{
    public class CreateNotificationDtoValidator : AbstractValidator<CreateNotificationDto>
    {
        public CreateNotificationDtoValidator()
        {
            RuleFor(x => x.Text)
                .NotEmpty().WithMessage("Text is required.")
                .MaximumLength(500).WithMessage("Maximum length for Text is 500 characters.");

            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("UserId must be a valid ID.");

            RuleFor(x => x.NotificationType)
                .IsInEnum().WithMessage("NotificationType must be a valid enum value.");
        }
    }
}
