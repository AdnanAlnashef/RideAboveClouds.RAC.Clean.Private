using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Helpers;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator", "Supervisor")]
    public class BanRiderRequestController : Controller
    {
        private readonly IClient _client;
        private readonly TokenHelper _tokenHelper;

        public BanRiderRequestController(IClient client, TokenHelper tokenHelper)
        {
            _client = client;
            _tokenHelper = tokenHelper;
        }

        public async Task<IActionResult> Index()
        {
            var role = _tokenHelper.GetRole();
            var appUserId = _tokenHelper.GetUserId();
            var requests = await _client.BanRiderRequestAllAsync();

            if (role == "Administrator" || role == "Supervisor")
            {
                var userRef = await _client.GetByApplicationUserIdAsync(appUserId);
                var userDetails = await _client.UserGETAsync(userRef.Id);
                int govId = userDetails.GovernorateId;

                requests = requests.Where(r => 
                    (r.Admin != null && r.Admin.GovernorateId == govId) || 
                    (r.Supervisor != null && r.Supervisor.GovernorateId == govId)
                ).ToList();
            }

            ViewBag.Role = role;
            return View(requests);
        }

        public async Task<IActionResult> ChangeStatus(int id, bool status)
        {
            var role = _tokenHelper.GetRole();
            if (role == "Supervisor")
            {
                return Unauthorized();
            }

            var updateDto = new UpdateBanRiderRequestDto
            {
                Id = id,
                Status = status
            };

            await _client.BanRiderRequestPUTAsync(updateDto);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateRequest(UpdateBanRiderRequestDto dto)
        {
            var role = _tokenHelper.GetRole();
            if (role == "Supervisor")
            {
                return Unauthorized();
            }

            await _client.BanRiderRequestPUTAsync(dto);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> RidersToBan()
        {
            var role = _tokenHelper.GetRole();
            if (role != "Supervisor")
            {
                return Unauthorized();
            }

            var appUserId = _tokenHelper.GetUserId();
            var userRef = await _client.GetByApplicationUserIdAsync(appUserId);
            var userDetails = await _client.UserGETAsync(userRef.Id);
            int govId = userDetails.GovernorateId;

            var allRiders = await _client.UserAllAsync("Rider");
            var riders = allRiders.Where(r => r.GovernorateId == govId).ToList();

            return View(riders);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRequest([FromBody] CreateBanRiderRequestDto dto)
        {
            var role = _tokenHelper.GetRole();
            if (role != "Supervisor")
            {
                return Unauthorized();
            }

            var appUserId = _tokenHelper.GetUserId();
            var userRef = await _client.GetByApplicationUserIdAsync(appUserId);
            
            dto.SupervisorId = userRef.Id;

            await _client.BanRiderRequestPOSTAsync(dto);
            return Ok();
        }
    }
}
