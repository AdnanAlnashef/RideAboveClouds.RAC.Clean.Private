using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface ISubscriptionTripRepository : IGenericRepository<SubscriptionTrip>
    {
        Task<List<SubscriptionTrip>> GetAllSubscriptionTripsWithDetailesAsync();
        Task<SubscriptionTrip> GetSubscriptionTripByIdAsync(int id);
        Task<SubscriptionTrip> GetSubscriptionTripByConfirmationCodeAsync(int userId, Guid codeConfirmation);
        Task<List<SubscriptionTrip>> GetAllSubsciptionTripsByUserIdAsync(int userId);
    }
}
