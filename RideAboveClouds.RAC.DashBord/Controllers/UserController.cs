using System.Collections.ObjectModel;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Services.Base;
using RideAboveClouds.RAC.DashBord.ViewModels;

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
        public async Task<IActionResult> Index(string? id = null)
        {
            ICollection<UserDto> users = new Collection<UserDto>();
            if (!string.IsNullOrWhiteSpace(id))
            {
                users = await _client.GetAllUsersByGovernorateAsync(id);
            }
            else
            {
                users = await _client.UserAllAsync();
            }

            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> BnnedUser(int id, bool isBanned)
        {
            await _client.ChangeUserBannedStatusAsync(id, isBanned);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ActiveUser(int id, bool isActive)
        {
            await _client.ChangeUserActiveStatusAsync(id, isActive);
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
                UserName = request.UserName,
                PhoneNumber = request.PhoneNumber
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
        public async Task<IActionResult> DeleteUser(int id)
        {
            await _client.UserDELETEAsync(id);

            return RedirectToAction("Index");
        }
    }
}
