using RideAboveClouds.RAC.Application.DTOs.SubscriptionTripDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface ISubscriptionTripService
    {
        Task<int> AddSubscriptionTripAsync(CreateSubscriptionTripDto subscriptionTripDto);
        Task DeleteSubscriptionTripAsync(int subscriptionId);
        Task<List<SubscriptionTripDto>> GetAllSubscriptionTripsAsync();
        Task<SubscriptionTripDto> GetSubscriptionTripByIdAsync(int subscriptionId);
        Task<List<SubscriptionTripDto>> GetAllSubscriptionTripsByUserIdAsync(int userId);
        Task<int> AddSubscriptionTripByPackagePlanAsync(CreateSubscriptionTripDto subscriptionTripDto);
    }
}
