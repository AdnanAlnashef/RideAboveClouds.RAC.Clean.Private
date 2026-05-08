using RideAboveClouds.RAC.DashBord.Models.Auth;
using RideAboveClouds.RAC.SharedProject.Errors;

namespace RideAboveClouds.RAC.DashBord.Services.Auth
{
    public interface IAuthService
    {
        Task<AuthResponse> LoginAsync(AuthRequest loginDto);
    }
}
