using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator")]
    public class ShopePackagePlanController : Controller
    {
        private readonly IClient _client;

        public ShopePackagePlanController(IClient client)
        {
            _client = client;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await _client.ShopePackagePlanAllAsync();
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> CreatePackagePlan()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreatePackagePlan(CreateShopePackagePlanDto plan)
        {
            await _client.ShopePackagePlanPOSTAsync(plan);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> DeletePackagePlan(int id)
        {
            await _client.ShopePackagePlanDELETEAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> EditPackagePlan(int id)
        {
            var plan = await _client.ShopePackagePlanGETAsync(id);
            UpdateShopePackagePlanDto updDto = new UpdateShopePackagePlanDto
            {
                Id = id,
                Name = plan.Name,
                DurationInDays = plan.DurationInDays,
                Price = plan.Price,
                IsActive = plan.IsActive,
                ConfirmationCode = plan.ConfirmationCode
            };
            return View(updDto);
        }

        [HttpPost]
        public async Task<IActionResult> EditPackagePlan(UpdateShopePackagePlanDto plan)
        {
            await _client.ShopePackagePlanPUTAsync(plan);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ToggleActive(int id, bool isActive)
        {
            await _client.ChangeShopePackagePlanStatusAsync(id, isActive);
            return RedirectToAction("Index");
        }
    }
}
