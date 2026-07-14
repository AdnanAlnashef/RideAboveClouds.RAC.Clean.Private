using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface ITripRepository : IGenericRepository<Trip>
    {
        Task<List<Trip>> GetAllTripsWithDetailsAsync();
        Task<Trip> GetTripWithDetailsByIdAsync(int tripeId);
        Task<Trip> GetTripByConfrimationCodeAsync(Guid codeConfirmation);
        Task<List<Trip>> GetAllFreeAcceptedTripsAsync();
        Task<List<Trip>> GetAllPaidAcceptedTripsAsync();
        Task<List<Trip>> GetCompletedTripsByRiderIdAsync(int riderId);
        Task ChangeStatusForTripAsync(int tripId, bool status);
    }
}
