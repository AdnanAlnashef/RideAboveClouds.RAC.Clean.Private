using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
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
    }
}
