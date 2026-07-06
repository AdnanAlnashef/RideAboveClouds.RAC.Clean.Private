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
    }
}
