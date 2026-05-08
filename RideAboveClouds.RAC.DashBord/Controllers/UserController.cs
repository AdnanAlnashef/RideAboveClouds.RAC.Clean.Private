using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Services.Base;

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
            ViewBag.governorates = await _client.GovernorateAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserBySuperAdminRequest request)
        {
            request.Banned = false;
            request.IsActive = true;
            request.PhotoUrl = "null";
            try
            {
                await _client.UserPOSTAsync(request);
                return RedirectToAction("Index");
            }
            catch (ApiException ex)
            {
                ViewBag.governorates = await _client.GovernorateAsync();

                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> DeleteUser(string id)
        {
            await _client.UserDELETEAsync(id);

            return RedirectToAction("Index");
        }
    }
}
