using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class TripReviewRepository : GenericRepository<TripReview>, ITripReviewRepository
    {
        public TripReviewRepository(RACDatabaseContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<TripReview>> GetAllTripReviewsWithDetailsAsync()
        {
            return await _context.TripReviews
                .Include(x => x.Subscriber)
                .Include(x => x.Trip)
                .ToListAsync();
        }

        public async Task<TripReview> GetTripReviewWithDetailsByIdAsync(int tripReviewId)
        {
            return await _context.TripReviews
                .Include(x => x.Subscriber)
                .Include(x => x.Trip)
                .FirstOrDefaultAsync(x => x.Id == tripReviewId);
        }
    }
}
