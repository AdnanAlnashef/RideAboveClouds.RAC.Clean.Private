using FluentValidation;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.SubscriptionTripDtos;

namespace RideAboveClouds.RAC.Application.Validations.SubscriptionTripValidation
{
    public class CreateSubscriptionDtoValidator : AbstractValidator<CreateSubscriptionTripDto>
    {
        private readonly ISubscriptionTripRepository _subscriptionTripRepository;
        private readonly ITripRepository _tripRepository;

        public CreateSubscriptionDtoValidator(ISubscriptionTripRepository subscriptionTripRepository,
            ITripRepository tripRepository)
        {
            _subscriptionTripRepository = subscriptionTripRepository;
            _tripRepository = tripRepository;

            RuleFor(x => x.SubscriberId)
                .NotEmpty().WithMessage("SubscriberId is required.")
                .GreaterThan(0).WithMessage("SubscriberId must be greater than 0.")
                .MustAsync(ValidateSubscription)
                .WithMessage("You are automatically enrolled in a trip. You cannot subscribe to a trip now until the current trip ends.");

            RuleFor(x => x.TripId)
                .NotEmpty().WithMessage("TripId is required.")
                .GreaterThan(0).WithMessage("TripId must be greater than 0.")
                .MustAsync(ValidationForRiders).WithMessage("This trip is full. Please choose another trip.");
        }

        private async Task<bool> ValidationForRiders(int tripId, CancellationToken token)
        {
            var subscriptions = await _subscriptionTripRepository
                .GetAllSubscriptionTripsWithDetailesAsync();

            var ridersCount = subscriptions.Count(s =>
                s.TripId == tripId &&
                s.Status);

            var trip = await _tripRepository.GetByIdAsync(tripId);

            if (trip == null)
                return false;

            return !(ridersCount >= trip.RangeRiders);
        }

        private async Task<bool> ValidateSubscription(int subscriberId, CancellationToken token)
        {
            var subscriptions = await _subscriptionTripRepository
                .GetAllSubscriptionTripsWithDetailesAsync();

            var hasActiveSubscription = subscriptions.Any(s =>
                s.SubscriberId == subscriberId &&
                s.Status &&
                s.Trip != null &&
                s.Trip.DateTime > DateTime.Now);

            return !hasActiveSubscription;
        }
    }
}
