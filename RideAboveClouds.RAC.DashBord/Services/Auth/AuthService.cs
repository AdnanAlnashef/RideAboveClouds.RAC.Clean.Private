using RideAboveClouds.RAC.DashBord.Services.Auth;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IClient _client;

        public AuthService(IClient client)
        {
            _client = client;
        }

        public async Task<Models.Auth.AuthResponse> LoginAsync(Models.Auth.AuthRequest loginDto)
        {
            Services.Base.AuthRequest authRequest = new Services.Base.AuthRequest
            {
                Email = loginDto.Email,
                Password = loginDto.Password,
            };

            var result = await _client.LoginAsync(authRequest);

            var data = new Models.Auth.AuthResponse
            {
                Email = result.Email,
                UserName = result.UserName,
                Token = result.Token,
                Id = result.Id,
            };

            return data;
        }
    }
}
