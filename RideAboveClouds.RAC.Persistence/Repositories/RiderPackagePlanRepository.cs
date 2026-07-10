using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class RiderPackagePlanRepository : GenericRepository<RiderPackagePlan>, IRiderPackagePlanRepository
    {
        public RiderPackagePlanRepository(RACDatabaseContext context) : base(context)
        {

        }

        public async Task<List<RiderPackagePlan>> GetAllActiveRiderPackagePlansAsync()
        {
            return await _context.RiderPackagePlans.Where(p => p.IsActive).ToListAsync();
        }

        public async Task<RiderPackagePlan> GetRiderPackagePlanByConfirmationCodeAsync(Guid codeConfirmation)
        {
            var plan = await _context.RiderPackagePlans.FirstOrDefaultAsync(p => p.ConfirmationCode == codeConfirmation);

            return plan;
        }
    }
}
