using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator")]
    public class RiderPackagePlanController : Controller
    {
        private readonly IClient _client;

        public RiderPackagePlanController(IClient client)
        {
            _client = client;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await _client.RiderPackagePlanAllAsync();
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> CreatePackagePlan()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreatePackagePlan(CreateRiderPackagePlanDto plan)
        {
            await _client.RiderPackagePlanPOSTAsync(plan);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> DeletePackagePlan(int id)
        {
            await _client.RiderPackagePlanDELETEAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> EditPackagePlan(int id)
        {
            var plan = await _client.RiderPackagePlanGETAsync(id);
            UpdateRiderPackagePlanDto updDto = new UpdateRiderPackagePlanDto
            {
                Id = id,
                Name = plan.Name,
                DurationInDays = plan.DurationInDays,
                Price = plan.Price,
                IsActive = plan.IsActive,
                ConfirmationCode = plan.ConfirmationCode,
                TripNumber = plan.TripNumber
            };
            return View(updDto);
        }

        [HttpPost]
        public async Task<IActionResult> EditPackagePlan(UpdateRiderPackagePlanDto plan)
        {
            await _client.RiderPackagePlanPUTAsync(plan);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ToggleActive(int id, bool isActive)
        {
            await _client.ChangeRiderPackagePlanStatusAsync(id, isActive);
            return RedirectToAction("Index");
        }
    }
}
