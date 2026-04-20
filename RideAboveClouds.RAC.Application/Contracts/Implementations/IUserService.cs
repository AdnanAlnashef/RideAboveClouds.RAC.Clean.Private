using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Application.Models.Identity;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface IUserService
    {
        Task<List<UserDto>> GetUsersAsync();
        Task<UserDto> GetUserByIdAsync(string userId);
        public string UserId { get; }
        Task ChangeBannedForUserAsync(int userId, bool isBanned);
        Task ChangeIsActiveForUserAsync(int userId, bool isActive);
        Task<string> CreateUserBySuperAdminAsync(CreateUserBySuperAdminRequest request);
    }
}
