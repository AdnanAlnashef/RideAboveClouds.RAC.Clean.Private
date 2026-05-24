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

    }
}
