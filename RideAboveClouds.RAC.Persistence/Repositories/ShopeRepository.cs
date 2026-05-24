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
    }
}
