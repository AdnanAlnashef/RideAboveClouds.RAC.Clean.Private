using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class TripRepository : GenericRepository<Trip>, ITripRepository
    {
        public TripRepository(RACDatabaseContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<Trip>> GetAllTripsWithDetailsAsync()
        {
            var trips = await _context.Trips.Include(x => x.Track).Include(x => x.User).ToListAsync();
            return trips;
        }

        public async Task<Trip> GetTripWithDetailsByIdAsync(int tripId)
        {
            var trip = await _context.Trips.Include(x => x.Track).Include(x => x.User).FirstOrDefaultAsync
                (x => x.Id == tripId);

            return trip;
        }
    }
}
