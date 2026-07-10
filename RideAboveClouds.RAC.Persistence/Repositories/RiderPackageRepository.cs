using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class RiderPackageRepository : GenericRepository<RiderPackage>, IRiderPackageRepository
    {
        public RiderPackageRepository(RACDatabaseContext context) : base(context)
        {

        }

        public async Task<List<RiderPackage>> GetAllRiderPackagesWithDetailsAsync()
        {
            var packages = await _context.RiderPackages
                .Include(rp => rp.Rider)
                .Include(rp => rp.RiderPackagePlan)
                .ToListAsync();

            return packages;
        }

        public async Task<List<RiderPackage>> GetAllActiveRiderPackagesWithDetailsAsync()
        {
            return await _context.RiderPackages
                .AsNoTracking()
                .Include(rp => rp.Rider)
                .Include(rp => rp.RiderPackagePlan)
                .Where(rp => rp.Status)
                .ToListAsync();
        }

        public async Task<RiderPackage> GetRiderPackageByConfirmationCodeAsync(int riderId, Guid codeConfirmation)
        {
            var package = await _context.RiderPackages
                .Include(rp => rp.Rider)
                .Include(rp => rp.RiderPackagePlan)
                .FirstOrDefaultAsync(p => p.RiderPackagePlan.ConfirmationCode == codeConfirmation && p.RiderId == riderId);

            return package;
        }

        public async Task<RiderPackage> GetRiderPackageByRiderIdAsync(int riderId)
        {
            var package = await _context.RiderPackages
                .Include(rp => rp.Rider)
                .Include(rp => rp.RiderPackagePlan)
                .FirstOrDefaultAsync(rp => rp.RiderId == riderId);

            return package;
        }

        public async Task<RiderPackage> GetRiderPackageWithDetailsByIdAsync(int id)
        {
            var package = await _context.RiderPackages
                .Include(rp => rp.Rider)
                .Include(rp => rp.RiderPackagePlan)
                .FirstOrDefaultAsync(rp => rp.Id == id);

            return package;
        }
    }
}
