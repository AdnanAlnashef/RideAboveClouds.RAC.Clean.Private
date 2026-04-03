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
    }
}
