using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class TripRequestRepository : GenericRepository<TripRequest>, ITripRequestRepository
    {
        public TripRequestRepository(RACDatabaseContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<TripRequest>> GetAllTripRequestsWithDetailsAsync()
        {
            return await _context.TripRequests
                .Include(x => x.Admin)
                .Include(x => x.Trip).ThenInclude(t => t.User)
                .Include(x => x.Trip.Track).ThenInclude(t => t.StartingPoint)
                .Include(x => x.Trip.Track).ThenInclude(t => t.EndingPoint)
                .ToListAsync();
        }

        public async Task<TripRequest> GetTripRequestWithDetailsByIdAsync(int tripRequestId)
        {
            return await _context.TripRequests
                .Include(x => x.Admin)
                .Include(x => x.Trip).ThenInclude(t => t.User)
                .Include(x => x.Trip.Track).ThenInclude(t => t.StartingPoint)
                .Include(x => x.Trip.Track).ThenInclude(t => t.EndingPoint)
                .FirstOrDefaultAsync(x => x.Id == tripRequestId);
        }
    }
}
