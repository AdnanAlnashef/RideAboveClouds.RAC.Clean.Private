using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Models.Auth;
using RideAboveClouds.RAC.DashBord.Services.Auth;


namespace RideAboveClouds.RAC.DashBord.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(AuthRequest authRequest)
        {
            var response = await _authService.LoginAsync(authRequest);

            var role = GetRoleFromToken(response.Token);
            if (string.Equals(role, "Rider", StringComparison.OrdinalIgnoreCase))
            {
                HttpContext.Session.SetString("InfoMessageKey", "auth_rider_mobile_app");
                return RedirectToAction(nameof(Login));
            }

            Response.Cookies.Append("AccessToken", response.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict
            });

            return RedirectToAction("Index", "DashBord");
        }

        public IActionResult Logout()
        {
            Response.Cookies.Delete("AccessToken");

            return RedirectToAction("Index", "Home");
        }

        private static string GetRoleFromToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return string.Empty;

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            return jwt.Claims.FirstOrDefault(c =>
                       c.Type == "role" || c.Type == "roles" ||
                       c.Type == ClaimTypes.Role)
                   ?.Value ?? string.Empty;
        }
    }
}
