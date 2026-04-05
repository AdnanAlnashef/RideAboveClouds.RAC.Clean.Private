using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Application.Models.Identity;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.Application.Contracts.Persistence
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task CreateUserBySuperAdmin(CreateUserBySuperAdminRequest request);
    }
}
