using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class ShopePackageRepository : GenericRepository<ShopePackage>, IShopePackageRepository
    {

        public ShopePackageRepository(RACDatabaseContext context) : base(context)
        {
            
        }

        public async Task<List<ShopePackage>> GetAllShopePackagesWithDetailsAsync()
        {
            var plans = await _context.ShopePackages
                .Include(sp => sp.Shope)
                .Include(sp => sp.ShopePachagePlan)
                .Include(sp => sp.Shope.Area)
                .Include(sp => sp.Shope.Area.Governorate)
                .ToListAsync();

            return plans;
        }

        public async Task<List<ShopePackage>> GetAllActiveShopePackagesByGovernorateAsync(int governorateId)
        {
            return await _context.ShopePackages
                .AsNoTracking()
                .Include(sp => sp.Shope)
                    .ThenInclude(shope => shope.Area)
                        .ThenInclude(area => area.Governorate)
                .Include(sp => sp.ShopePachagePlan)
                .Where(sp => sp.Status && sp.Shope.Area.GovernorateId == governorateId)
                .ToListAsync();
        }

        public async Task<ShopePackage> GetShopePackageByConfirmationCodeAsync(int userId, Guid codeConfirmation)
        {
            var plan = await _context.ShopePackages
                .Include(sp => sp.Shope)
                .Include(sp => sp.ShopePachagePlan)
                .Include(sp => sp.Shope.Area)
                .Include(sp => sp.Shope.Area.Governorate)
                .FirstOrDefaultAsync(p => p.ShopePachagePlan.ConfirmationCode == codeConfirmation && p.ShopeId == userId);

            return plan;
        }

        public async Task<ShopePackage> GetShopePackageWithDetailsByIdAsync(int id)
        {
            var plan = await _context.ShopePackages
                .Include(sp => sp.Shope)
                .Include(sp => sp.ShopePachagePlan)
                .Include(sp => sp.Shope.Area)
                .Include(sp => sp.Shope.Area.Governorate)
                .FirstOrDefaultAsync(sp => sp.Id == id);

            return plan;
        }
    }
}
