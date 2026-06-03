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

        public async Task<List<SubscriptionTrip>> GetAllSubscriptionTripsWithDetailesAsync()
        {
            var subs = await _context.SubscriptionTrips.Include(x => x.Subscriber).Include(x => x.Trip).ToListAsync();

            return subs;
        }

        public async Task<SubscriptionTrip> GetSubscriptionTripByConfirmationCodeAsync(Guid codeConfirmation)
        {
            var sub = await _context.SubscriptionTrips
                .Include(x => x.Subscriber)
                .Include(x => x.Trip)
                .FirstOrDefaultAsync(x => x.Trip.ConfirmationCode == codeConfirmation);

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
