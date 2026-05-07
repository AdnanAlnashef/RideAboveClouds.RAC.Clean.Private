using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Domain;
using RideAboveClouds.RAC.Persistence.DatabaseContext;

namespace RideAboveClouds.RAC.Persistence.Repositories
{
    public class ShopePackageRepository : GenericRepository<ShopePackagePlan>, IShopePackagePlanRepository
    {
        public ShopePackageRepository(RACDatabaseContext databaseContext) : base(databaseContext)
        {

        }
    }
}
