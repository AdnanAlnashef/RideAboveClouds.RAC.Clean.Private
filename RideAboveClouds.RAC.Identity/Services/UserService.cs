using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.DTOs.UserDtos;
using RideAboveClouds.RAC.Application.Exceptions;
using RideAboveClouds.RAC.Identity.Models;

namespace RideAboveClouds.RAC.Identity.Services
{
    public class UserService : IUserServiceIdentity
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IPasswordHasher<ApplicationUser> _passwordHasher;

        public UserService(UserManager<ApplicationUser> userManager, IHttpContextAccessor contextAccessor,
            RoleManager<IdentityRole> roleManager, IPasswordHasher<ApplicationUser> passwordHasher)
        {
            _userManager = userManager;
            _contextAccessor = contextAccessor;
            _roleManager = roleManager;
            _passwordHasher = passwordHasher;
        }

        public string UserId { get => _contextAccessor.HttpContext?.User?.FindFirstValue("uid"); }

        public async Task<UserDto> GetUserByIdAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user.Id.ToString() == "be95b123-31f7-4311-ae7d-5ebd2199651c")
                throw new Exception("Sorry");

            return new UserDto
            {
                ApplicationUserId = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                DisplayName = user.DisplayName,
                UserName = user.UserName,
                NationalId = user.NationalId,
                GovernorateId = user.GovernorateId,
                IsActive = user.IsActive,
                Banned = user.Banned,
                PhotoUrl = user.PhotoUrl,
                Password = user.PasswordHash,
                PhoneNumber = user.PhoneNumber
            };
        }

        public async Task<List<UserDto>> GetUsersAsync(string? role)
        {
            IList<ApplicationUser> users;

            if (!string.IsNullOrWhiteSpace(role))
            {
                users = await _userManager.GetUsersInRoleAsync(role);
            }
            else
            {
                users = await _userManager.Users
                    .Where(x => x.Id.ToString() != "be95b123-31f7-4311-ae7d-5ebd2199651c")
                    .ToListAsync();
            }

            return users.Select(q => new UserDto
            {
                ApplicationUserId = q.Id,
                FirstName = q.FirstName,
                LastName = q.LastName,
                UserName = q.UserName,
                DisplayName = q.DisplayName,
                GovernorateId = q.GovernorateId,
                IsActive = q.IsActive,
                Banned = q.Banned,
                PhotoUrl = q.PhotoUrl,
                NationalId = q.NationalId,
                Email = q.Email,
                Password = q.PasswordHash,
                PhoneNumber = q.PhoneNumber
            }).ToList();
        }

        public async Task<List<string>> GetRolesForUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            return (await _userManager.GetRolesAsync(user)).ToList();
        }

        public async Task<bool> GetBannedStatus(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
                throw new NotFoundException("This User not found.", userId);

            return user.Banned;
        }

        public async Task<bool> GetIsActiveStatus(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            return user.IsActive;
        }

        public async Task UpdateUserAsync(UpdateUserDto userDto, string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            user.PhoneNumber = userDto.PhoneNumber;
            user.UserName = userDto.UserName;
            user.Email = userDto.Email;
            user.FirstName = userDto.FirstName;
            user.LastName = userDto.LastName;
            user.DisplayName = userDto.DisplayName;
            user.NationalId = userDto.NationalId;
            user.GovernorateId = userDto.GovernorateId;
            user.PhotoUrl = userDto.PhotoUrl;
            user.PasswordHash = _passwordHasher.HashPassword(user, userDto.Password);

            await _userManager.UpdateAsync(user);
        }

        public async Task DeleteUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            await _userManager.DeleteAsync(user);
        }

        public async Task<UserDto?> GetAdminByGovernorateAsync(int governorateId)
        {
            var admins = await _userManager.GetUsersInRoleAsync("Administrator");

            var user = admins.FirstOrDefault(x => x.GovernorateId == governorateId);

            if (user == null)
                return null;

            return new UserDto
            {
                ApplicationUserId = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                DisplayName = user.DisplayName,
                UserName = user.UserName,
                NationalId = user.NationalId,
                GovernorateId = user.GovernorateId,
                IsActive = user.IsActive,
                Banned = user.Banned,
                PhotoUrl = user.PhotoUrl,
                Password = user.PasswordHash,
                PhoneNumber = user.PhoneNumber
            };
        }

        public async Task<List<UserDto>> GetAllUsersByGovernorateAsync(int governorateId)
        {
            var users = await _userManager.Users
                .Where(u => u.GovernorateId == governorateId)
                .ToListAsync();

            var result = new List<UserDto>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                if (roles.Contains("Administrator") || roles.Contains("SuperAdmin"))
                    continue;

                result.Add(new UserDto
                {
                    ApplicationUserId = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    UserName = user.UserName,
                    DisplayName = user.DisplayName,
                    GovernorateId = user.GovernorateId,
                    IsActive = user.IsActive,
                    Banned = user.Banned,
                    PhotoUrl = user.PhotoUrl,
                    NationalId = user.NationalId,
                    Email = user.Email,
                    Password = user.PasswordHash,
                    PhoneNumber = user.PhoneNumber
                });
            }

            return result;
        }

        public async Task<List<UserDto>> GetAllUsersByGovernorateWithRoleAsync(int governorateId, string role)
        {
            var users = await _userManager.Users
                .Where(u => u.GovernorateId == governorateId)
                .ToListAsync();

            var result = new List<UserDto>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                if (!roles.Contains(role))
                    continue;

                result.Add(new UserDto
                {
                    ApplicationUserId = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    UserName = user.UserName,
                    DisplayName = user.DisplayName,
                    GovernorateId = user.GovernorateId,
                    IsActive = user.IsActive,
                    Banned = user.Banned,
                    PhotoUrl = user.PhotoUrl,
                    NationalId = user.NationalId,
                    Email = user.Email,
                    Password = user.PasswordHash,
                    PhoneNumber = user.PhoneNumber
                });
            }

            return result;
        }

        public async Task<int> GetUserCountByRoleAsync(string role)
        {
            var users = await _userManager.GetUsersInRoleAsync(role);
            return users.Count;
        }
    }
}
