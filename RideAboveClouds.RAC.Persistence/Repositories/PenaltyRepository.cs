using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class PenaltyRepository : GenericRepository<Penalty>, IPenaltyRepository
    {
        public PenaltyRepository(RACDatabaseContext context) : base(context)
        {

        }

        public async Task<List<Penalty>> GetAllPenaltiesWithDetailsAsync()
        {
            return await _context.Penalties.Include(x => x.User).ToListAsync();
        }

        public async Task<Penalty> GetPenaltyWithDetailsByIdAsync(int penaltyId)
        {
            return await _context.Penalties.Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Id == penaltyId);
        }
    }
}
