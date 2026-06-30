using RideAboveClouds.RAC.Application.DTOs.UserDtos;
using RideAboveClouds.RAC.Application.Models.Identity;

namespace RideAboveClouds.RAC.Application.Contracts.Implementations
{
    public interface IUserService
    {
        Task<List<UserDto>> GetUsersAsync(string? role = null);
        Task<UserDto> GetUserByIdAsync(int userId);
        Task<UserDto> GetUserByApplicationUserAsync(string applicationUserId);
        public string UserId { get; }
        Task ChangeBannedForUserAsync(int userId, bool isBanned);
        Task ChangeIsActiveForUserAsync(int userId, bool isActive);
        Task<string> CreateUserBySuperAdminAsync(CreateUserBySuperAdminRequest request);
        Task UpdateUserAsync(UpdateUserDto user);
        Task DeleteUserAsync(int userId);
        Task<List<UserForMobileApplicationDto>> GetFirst100UsersSortDescAsync();
        Task<List<UserDto>> GetAllUsersByGovernorateAdminAsync(string adminId, string? role = null);
        Task<string> GetRoleForUserAsync(string userId);
    }
}
