using System.Collections.Generic;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface ITripRequestRepository : IGenericRepository<TripRequest>
    {
        Task<List<TripRequest>> GetAllTripRequestsWithDetailsAsync();
        Task<TripRequest> GetTripRequestWithDetailsByIdAsync(int tripRequestId);
    }
}
