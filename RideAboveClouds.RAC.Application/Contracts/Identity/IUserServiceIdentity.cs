using RideAboveClouds.RAC.Application.DTOs.UserDtos;

namespace RideAboveClouds.RAC.Application.Contracts.Identity
{
    public interface IUserServiceIdentity
    {
        Task<List<UserDto>> GetUsersAsync(string? role = null);
        Task<UserDto> GetUserByIdAsync(string userId);
        public string UserId { get; }
        Task<List<string>> GetRolesForUserAsync(string userId);
        Task<bool> GetBannedStatus(string userId);
        Task<bool> GetIsActiveStatus(string userId);
        Task UpdateUserAsync(UpdateUserDto userDto, string userId);
        Task DeleteUserAsync(string userId);
        Task<UserDto> GetAdminByGovernorateAsync(int governorateId);
        Task<List<UserDto>> GetAllUsersByGovernorateAsync(int governorateId);
        Task<List<UserDto>> GetAllUsersByGovernorateWithRoleAsync(int governorateId, string role);
        Task<int> GetUserCountByRoleAsync(string role);
    }
}
