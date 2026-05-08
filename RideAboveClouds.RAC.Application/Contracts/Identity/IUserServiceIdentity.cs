using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Application.DTOs.UserDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Identity
{
    public interface IUserServiceIdentity
    {
        Task<List<UserDto>> GetUsersAsync();
        Task<UserDto> GetUserByIdAsync(string userId);
        public string UserId { get; }
        Task<List<string>> GetRolesForUserAsync(string userId);
        Task<bool> GetBannedStatus(string userId);
        Task<bool> GetIsActiveStatus(string userId);
        Task UpdateUserAsync(UpdateUserDto userDto, string userId);
        Task DeleteUserAsync(string userId);
    }
}
