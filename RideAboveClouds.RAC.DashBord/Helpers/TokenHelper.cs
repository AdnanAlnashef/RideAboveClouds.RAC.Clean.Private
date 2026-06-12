using System.IdentityModel.Tokens.Jwt;

namespace RideAboveClouds.RAC.DashBord.Helpers
{
    public class TokenHelper
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TokenHelper(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetToken()
        {
            return _httpContextAccessor.HttpContext?.Request.Cookies["AccessToken"];
        }

        public string GetUserId()
        {
            var token = GetToken();

            if (string.IsNullOrEmpty(token))
                return string.Empty;

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            return jwt.Claims.FirstOrDefault(c => c.Type == "uid")?.Value ?? string.Empty;
        }

        public string GetRole()
        {
            var token = GetToken();

            if (string.IsNullOrEmpty(token))
                return string.Empty;

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            return jwt.Claims.FirstOrDefault(c =>
                       c.Type == "role" || c.Type == "roles" ||
                       c.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role")
                   ?.Value ?? string.Empty;
        }
    }
}
