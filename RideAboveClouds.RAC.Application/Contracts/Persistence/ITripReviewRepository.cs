using System.Collections.Generic;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface ITripReviewRepository : IGenericRepository<TripReview>
    {
        Task<List<TripReview>> GetAllTripReviewsWithDetailsAsync();
        Task<TripReview> GetTripReviewWithDetailsByIdAsync(int tripReviewId);
    }
}
