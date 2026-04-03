using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RideAboveClouds.RAC.DashBord.Models;
using RideAboveClouds.RAC.DashBord.Models.Auth;
using RideAboveClouds.RAC.DashBord.Services.Auth;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    public class AuthController : BaseController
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
            var (response, problem) = await _authService.LoginAsync(authRequest);

            if (problem is not null)
            {
                return HandleError(problem);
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

            // إعادة التوجيه لصفحة تسجيل الدخول
            return RedirectToAction("Index", "Home");
        }
    }
}
