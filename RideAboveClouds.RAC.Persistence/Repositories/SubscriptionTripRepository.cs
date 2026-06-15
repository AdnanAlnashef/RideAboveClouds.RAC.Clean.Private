using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class SubscriptionTripRepository : GenericRepository<SubscriptionTrip>, ISubscriptionTripRepository
    {
        public SubscriptionTripRepository(RACDatabaseContext context) : base(context)
        {

        }

        public async Task<List<SubscriptionTrip>> GetAllSubsciptionTripsByUserIdAsync(int userId)
        {
            var subs = await _context.SubscriptionTrips.Include(s => s.Trip).Include(s => s.Subscriber)
                .Where(s => s.SubscriberId == userId && s.Trip.Status == true).ToListAsync();

            return subs;
        }

        public async Task<List<SubscriptionTrip>> GetAllSubscriptionTripsWithDetailesAsync()
        {
            var subs = await _context.SubscriptionTrips.Include(x => x.Subscriber).Include(x => x.Trip)
                .Include(x => x.Trip.Track).ToListAsync();

            return subs;
        }

        public async Task<SubscriptionTrip> GetSubscriptionTripByConfirmationCodeAsync(int userId, Guid codeConfirmation)
        {
            var sub = await _context.SubscriptionTrips
                .Include(x => x.Subscriber)
                .Include(x => x.Trip)
                .FirstOrDefaultAsync(x => x.Trip.ConfirmationCode == codeConfirmation && x.SubscriberId == userId);

            return sub;
        }

        public async Task<SubscriptionTrip> GetSubscriptionTripByIdAsync(int id)
        {
            var sub = await _context.SubscriptionTrips.Include(x => x.Subscriber).Include(x => x.Trip)
                .FirstOrDefaultAsync(x => x.Id == id);

            return sub;
        }
    }
}
