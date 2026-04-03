using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Application.Models.Identity;

namespace RideAboveClouds.RAC.Application.Contracts.Identity
{
    public interface ISuperAdminService
    {
        Task<RegistrationResponse> CreateUserBySuperAdmin(CreateUserBySuperAdminRequest createUserBySuperAdminRequest);
        Task ChangeIsActiveForUser(string userId, bool isActive);
        Task ChangeBannedForUser(string userId, bool banned);
    }
}
