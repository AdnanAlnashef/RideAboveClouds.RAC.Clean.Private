
using RideAboveClouds.RAC.DashBord.Models.Auth;
using RideAboveClouds.RAC.DashBord.Services.Base;
using RideAboveClouds.RAC.SharedProject.Errors;

namespace RideAboveClouds.RAC.DashBord.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IClient _client;
        private readonly BaseApiException _executor;

        public AuthService(IClient client, BaseApiException exceutor)
        {
            _client = client;
            _executor = exceutor;
        }

        public async Task<(Models.Auth.AuthResponse data, ApiProblemDetails problem)> LoginAsync(Models.Auth.AuthRequest loginDto)
        {
            Services.Base.AuthRequest authRequest = new Services.Base.AuthRequest
            {
                Email = loginDto.Email,
                Password = loginDto.Password,
            };

            var (result, problem) = await _executor.Execute(() => _client.LoginAsync(authRequest));

            if (problem is not null)
                return (null, problem);


            var data = new Models.Auth.AuthResponse
            {
                Email = result.Email,
                UserName = result.UserName,
                Token = result.Token,
                Id = result.Id,
            };

            return (data, null);
        }
    }
}
