using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    //[AuthorizeRole("Administrator")]
    public class UserController : BaseController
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
            ViewBag.governorates = (await _client.GovernorateAsync())?.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserBySuperAdminRequest request)
        {
            return RedirectToAction("Index");
        }
    }
}
