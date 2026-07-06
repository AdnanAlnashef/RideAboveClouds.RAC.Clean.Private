using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class BanRiderRequestRepository : GenericRepository<BanRiderRequest>, IBanRiderRequestRepository
    {
        public BanRiderRequestRepository(RACDatabaseContext context) : base(context)
        {
        }

        public async Task<List<BanRiderRequest>> GetAllWithDetailsAsync()
        {
            return await _context.BanRiderRequests
                .Include(b => b.Rider)
                .Include(b => b.Supervisor)
                .Include(b => b.Admin)
                .ToListAsync();
        }

        public async Task<BanRiderRequest> GetByIdWithDetailsAsync(int id)
        {
            return await _context.BanRiderRequests
                .Include(b => b.Rider)
                .Include(b => b.Supervisor)
                .Include(b => b.Admin)
                .FirstOrDefaultAsync(b => b.Id == id);
        }
    }
}
