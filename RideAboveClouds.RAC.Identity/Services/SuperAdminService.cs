using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Models.Identity;
using RideAboveClouds.RAC.Application.Models.Identity.Enums;
using RideAboveClouds.RAC.Identity.Models;

namespace RideAboveClouds.RAC.Identity.Services
{
    public class SuperAdminService : ISuperAdminService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public SuperAdminService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task ChangeBannedForUser(string userId, bool banned)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                throw new NotFoundException("The User Id :", $"{userId}");

            user.Banned = banned;

            await _userManager.UpdateAsync(user);
        }

        public async Task ChangeIsActiveForUser(string userId, bool isActive)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                throw new NotFoundException("The User Id :", $"{userId}");

            user.IsActive = isActive;

            await _userManager.UpdateAsync(user);
        }

        public async Task<RegistrationResponse> CreateUserBySuperAdmin(CreateUserBySuperAdminRequest createUserBySuperAdminRequest)
        {
            var user = new ApplicationUser
            {
                UserName = createUserBySuperAdminRequest.UserName,
                Email = createUserBySuperAdminRequest.Email,
                FirstName = createUserBySuperAdminRequest.FirstName,
                LastName = createUserBySuperAdminRequest.LastName,
                DisplayName = createUserBySuperAdminRequest.DisplayName,
                NationalId = createUserBySuperAdminRequest.NationalId,
                GovernorateId = createUserBySuperAdminRequest.GovernorateId,
                IsActive = createUserBySuperAdminRequest.IsActive,
                Banned = createUserBySuperAdminRequest.Banned,
                PhotoUrl = createUserBySuperAdminRequest.PhotoUrl
            };

            var result = await _userManager.CreateAsync(user, createUserBySuperAdminRequest.Password);

            if (result.Succeeded)
            {
                switch(createUserBySuperAdminRequest.RegistrationType)
                {
                    case RegistrationTypeForSuperAdmin.Admin:
                        await _userManager.AddToRoleAsync(user, "Admin");
                        break;
                    case RegistrationTypeForSuperAdmin.Supervisor:
                        await _userManager.AddToRoleAsync(user, "Supervisor");
                        break;
                }
                return new RegistrationResponse { UserId = user.Id };
            }
            else
            {
                StringBuilder str = new StringBuilder();
                foreach (var error in result.Errors)
                    str.AppendFormat(".{0}\n", error.Description);
                throw new BadRequestException($"{str}");
            }
        }
    }
}
