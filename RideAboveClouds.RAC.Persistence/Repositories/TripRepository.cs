using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Domain.Enums;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class TripRepository : GenericRepository<Trip>, ITripRepository
    {
        public TripRepository(RACDatabaseContext dbContext) : base(dbContext)
        {
        }

        public async Task ChangeStatusForTripAsync(int tripId, bool status)
        {
            var trip = await _context.Trips.FirstOrDefaultAsync(t => t.Id == tripId);
            trip.Status = status;

            await _context.SaveChangesAsync();
        }

        public async Task<List<Trip>> GetAllFreeAcceptedTripsAsync()
        {
            var trips = await _context.Trips
                .Include(x => x.Track).ThenInclude(x => x.StartingPoint)
                .Include(x => x.Track).ThenInclude(x => x.EndingPoint)
                .Include(x => x.User)
                .Where(t => t.TripType == TripType.Free && t.Status == true).ToListAsync();

            return trips;
        }

        public async Task<List<Trip>> GetAllPaidAcceptedTripsAsync()
        {
            var trips = await _context.Trips
                .Include(x => x.Track).ThenInclude(x => x.StartingPoint)
                .Include(x => x.Track).ThenInclude(x => x.EndingPoint)
                .Include(x => x.User)
                .Where(t => t.TripType == TripType.Paid && t.Status == true).ToListAsync();

            return trips;
        }

        public async Task<List<Trip>> GetCompletedTripsByRiderIdAsync(int riderId)
        {
            var trips = await _context.Trips
                .Include(x => x.Track).ThenInclude(x => x.StartingPoint)
                .Include(x => x.Track).ThenInclude(x => x.EndingPoint)
                .Include(x => x.User)
                .Where(t => t.DateTime < DateTime.UtcNow
                            && t.Status == true
                            && _context.SubscriptionTrips.Any(s => s.SubscriberId == riderId && s.TripId == t.Id))
                .OrderByDescending(t => t.DateTime)
                .ToListAsync();

            return trips;
        }

        public async Task<List<Trip>> GetAllTripsWithDetailsAsync()
        {
            var trips = await _context.Trips.Include(x => x.Track).Include(x => x.User).ToListAsync();
            return trips;
        }

        public async Task<Trip> GetTripByConfrimationCodeAsync(Guid codeConfirmation)
        {
            var trip = await _context.Trips.FirstOrDefaultAsync(t => t.ConfirmationCode == codeConfirmation);

            return trip;
        }

        public async Task<Trip> GetTripWithDetailsByIdAsync(int tripId)
        {
            var trip = await _context.Trips
                .Include(x => x.Track).ThenInclude(t => t.StartingPoint)
                .Include(x => x.Track).ThenInclude(t => t.EndingPoint)
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Id == tripId);

            return trip;
        }
    }
}
