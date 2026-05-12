using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Services.Base;
using RideAboveClouds.RAC.DashBord.ViewModels;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    //[AuthorizeRole("Administrator")]
    public class UserController : Controller
    {
        private readonly IClient _client;

        public UserController(IClient client)
        {
            _client = client;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = await _client.UserAllAsync();
            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> BnnedUser(string id, bool isBanned)
        {
            await _client.BannedAsync(id, isBanned);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ActiveUser(string id, bool isActive)
        {
            await _client.IsActiveAsync(id, isActive);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> CreateUser()
        {
            ViewBag.governorates = await _client.GovernorateAllAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserBySuperAdminVM request)
        {
            CreateUserBySuperAdminRequest req = new CreateUserBySuperAdminRequest()
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                DisplayName = request.DisplayName,
                Banned = request.Banned,
                IsActive = request.IsActive,
                Password = request.Password,
                Email = request.Email,
                NationalId = request.NationalId,
                ExperianceYears = request.ExperianceYears,
                RegistrationType = request.RegistrationType,
                GovernorateId = request.GovernorateId,
                UserName = request.UserName
            };
            if (request.PhotoUrl is not null)
            {
                using var memoryStream = new MemoryStream();
                await request.PhotoUrl.CopyToAsync(memoryStream);
                byte[] imageBytes = memoryStream.ToArray();
                req.PhotoUrl = Convert.ToBase64String(imageBytes);
            }

            await _client.UserPOSTAsync(req);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> DeleteUser(string id)
        {
            await _client.UserDELETEAsync(id);

            return RedirectToAction("Index");
        }
    }
}
