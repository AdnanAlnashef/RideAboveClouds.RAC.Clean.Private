using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class ShopeRepository : GenericRepository<Shope>, IShopeRepository
    {
        public ShopeRepository(RACDatabaseContext context) : base(context)
        {

        }

        public async Task<List<Shope>> GetAllShopesWithDetailsAsync()
        {
            var shopes = await _context.Shopes.Include(s => s.Area)
                .ToListAsync();
            return shopes;
        }

        public async Task<Shope> GetShopeWithDetailsByCodeAsync(Guid code)
        {
            var shope = await _context.Shopes.Include(s => s.Area)
                .FirstOrDefaultAsync(s => s.Code == code);

            return shope;
        }

        public async Task<Shope> GetShopeWithDetailsByIdAsync(int shopeId)
        {
            var shope = await _context.Shopes.Include(s => s.Area)
                .FirstOrDefaultAsync(s => s.Id == shopeId);
            return shope;
        }
    }
}
