using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    }
}
