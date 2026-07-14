using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Services.Base;
using RideAboveClouds.RAC.DashBord.ViewModels;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator")]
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
            List<UserWithRoleViewModel> enrichedUsers = new List<UserWithRoleViewModel>();

            if (!string.IsNullOrWhiteSpace(id))
            {
                var users = await _client.GetAllUsersByGovernorateAsync(id);
                var tasks = users.Select(async u =>
                {
                    return new UserWithRoleViewModel
                    {
                        User = u,
                        Role = await _client.GetRoleByUserIdAsync(u.ApplicationUserId)
                    };
                });
                enrichedUsers = (await Task.WhenAll(tasks)).ToList();
            }
            else
            {
                try
                {
                    var riders = await _client.UserAllAsync("Rider");
                    enrichedUsers.AddRange(riders.Select(u => new UserWithRoleViewModel
                    {
                        User = u,
                        Role = "Rider"
                    }));
                }
                catch { }

                try
                {
                    var supervisors = await _client.UserAllAsync("Supervisor");
                    enrichedUsers.AddRange(supervisors.Select(u => new UserWithRoleViewModel
                    {
                        User = u,
                        Role = "Supervisor"
                    }));
                }
                catch { }

                try
                {
                    var admins = await _client.UserAllAsync("Administrator");
                    enrichedUsers.AddRange(admins.Select(u => new UserWithRoleViewModel
                    {
                        User = u,
                        Role = "Admin"
                    }));
                }
                catch { }

                try
                {
                    var paymentPoints = await _client.UserAllAsync("PaymentPoint");
                    enrichedUsers.AddRange(paymentPoints.Select(u => new UserWithRoleViewModel
                    {
                        User = u,
                        Role = "PaymentPoint"
                    }));
                }
                catch { }

                try
                {
                    var companies = await _client.UserAllAsync("Company");
                    enrichedUsers.AddRange(companies.Select(u => new UserWithRoleViewModel
                    {
                        User = u,
                        Role = "Company"
                    }));
                }
                catch { }
            }

            return View(enrichedUsers);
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

        [HttpGet]
        public async Task<IActionResult> RiderRankings()
        {
            try
            {
                var topRiders = await _client.GetFirst100UsersAsync();
                return View(topRiders);
            }
            catch (Exception)
            {
                return View(new List<UserForMobileApplicationDto>());
            }
        }
    }
}
