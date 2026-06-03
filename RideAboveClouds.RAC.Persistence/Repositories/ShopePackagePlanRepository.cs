using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class ShopePackagePlanRepository : GenericRepository<ShopePackagePlan>, IShopePackagePlanRepository
    {
        public ShopePackagePlanRepository(RACDatabaseContext databaseContext) : base(databaseContext)
        {

        }

        public async Task<ShopePackagePlan> GetShopPackagePlanByConfirmationCodeAsync(Guid codeConfirmation)
        {
            var plan = await _context.ShopePachagePlans.FirstOrDefaultAsync(p => p.ConfirmationCode == codeConfirmation);

            return plan;
        }
    }
}
