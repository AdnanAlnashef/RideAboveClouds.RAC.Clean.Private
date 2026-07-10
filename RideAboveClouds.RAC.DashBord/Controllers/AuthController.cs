using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Models.Auth;
using RideAboveClouds.RAC.DashBord.Services.Auth;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IClient _client;

        public AuthController(IAuthService authService, IClient client)
        {
            _authService = authService;
            _client = client;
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
        public async Task<IActionResult> Login(Models.Auth.AuthRequest authRequest)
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

        [HttpGet]
        public async Task<IActionResult> Register()
        {
            ViewBag.Governorates = await _client.GovernorateAllAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RegisterRider(RegistrationRequset request, IFormFile? PhotoFile)
        {
            request.RegistrationType = RegistrationType.Rider;
            if (PhotoFile is not null)
            {
                using var ms = new MemoryStream();
                await PhotoFile.CopyToAsync(ms);
                byte[] imageBytes = ms.ToArray();
                request.PhotoUrl = Convert.ToBase64String(imageBytes);
                request.PhotoFile = imageBytes;
            }

            await _client.RegisterAsync(request);
            HttpContext.Session.SetString("InfoMessageKey", "auth_rider_msg");
            return RedirectToAction(nameof(Login));
        }

        [HttpPost]
        public async Task<IActionResult> RegisterSupervisor(RegistrationRequset request, IFormFile? PhotoFile)
        {
            request.RegistrationType = RegistrationType.Supervisor;
            if (PhotoFile is not null)
            {
                using var ms = new MemoryStream();
                await PhotoFile.CopyToAsync(ms);
                byte[] imageBytes = ms.ToArray();
                request.PhotoUrl = Convert.ToBase64String(imageBytes);
                request.PhotoFile = imageBytes;
            }

            await _client.RegisterAsync(request);
            HttpContext.Session.SetString("InfoMessageKey", "auth_non_rider_msg");
            return RedirectToAction(nameof(Login));
        }

        [HttpPost]
        public async Task<IActionResult> RegisterCompany(CompanyRegistrationRequest request, IFormFile? PhotoFile)
        {
            if (PhotoFile is not null)
            {
                using var ms = new MemoryStream();
                await PhotoFile.CopyToAsync(ms);
                byte[] imageBytes = ms.ToArray();
                request.PhotoUrl = Convert.ToBase64String(imageBytes);
                request.PhotoFile = imageBytes;
            }

            await _client.CompanyPOSTAsync(request);
            HttpContext.Session.SetString("InfoMessageKey", "auth_non_rider_msg");
            return RedirectToAction(nameof(Login));
        }

        [HttpPost]
        public async Task<IActionResult> RegisterPaymentPoint(PaymentPointRegistrationRequest request, IFormFile? PhotoFile)
        {
            if (PhotoFile is not null)
            {
                using var ms = new MemoryStream();
                await PhotoFile.CopyToAsync(ms);
                byte[] imageBytes = ms.ToArray();
                request.PhotoUrl = Convert.ToBase64String(imageBytes);
                request.PhotoFile = imageBytes;
            }

            await _client.PaymentpointAsync(request);
            HttpContext.Session.SetString("InfoMessageKey", "auth_non_rider_msg");
            return RedirectToAction(nameof(Login));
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
