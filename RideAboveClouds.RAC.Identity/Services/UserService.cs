using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Application.Models.Identity;
using RideAboveClouds.RAC.Identity.Models;

namespace RideAboveClouds.RAC.Identity.Services
{
    public class UserService : IUserServiceIdentity
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserService(UserManager<ApplicationUser> userManager, IHttpContextAccessor contextAccessor,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _contextAccessor = contextAccessor;
            _roleManager = roleManager;
        }

        public string UserId { get => _contextAccessor.HttpContext?.User?.FindFirstValue("uid"); }

        public async Task<UserDto> GetUserByIdAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            return new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                DisplayName = user.DisplayName,
                UserName = user.UserName,
                NationalId = user.NationalId,
                GovernorateId = user.GovernorateId,
                IsActive = user.IsActive,
                Banned = user.Banned,
                PhotoUrl = user.PhotoUrl
            };
        }

        public async Task<List<UserDto>> GetUsersAsync()
        {
            //if (!await _roleManager.RoleExistsAsync(roleName))
            //{
            //    throw new NotFoundException("Ther", roleName);
            //}

            var users = await _userManager.Users.ToListAsync();
            return users.Select(q => new UserDto
            {
                Id = q.Id,
                FirstName = q.FirstName,
                LastName = q.LastName,
                UserName = q.UserName,
                DisplayName = q.DisplayName,
                GovernorateId = q.GovernorateId,
                IsActive = q.IsActive,
                Banned = q.Banned,
                PhotoUrl = q.PhotoUrl,
                NationalId = q.NationalId,
                Email = q.Email
            }).ToList();
        }
    }
}
