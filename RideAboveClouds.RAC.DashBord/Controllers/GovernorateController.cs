using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator")]
    public class GovernorateController : Controller
    {
        private readonly IClient _client;

        public GovernorateController(IClient client)
        {
            _client = client;
        }

        public async Task<IActionResult> Index()
        {
            var govs = await _client.GovernorateAllAsync();
            return View(govs);
        }

        [HttpGet]
        public async Task<IActionResult> AddGovernorate()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddGovernorate(CreateGovernorateDto governorate)
        {
            await _client.GovernoratePOSTAsync(governorate);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> DeleteGovernorate(int id)
        {
            await _client.GovernorateDELETEAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> EditeGovernorate(int id)
        {
            var governorate = await _client.GovernorateGETAsync(id);
            return View(governorate);
        }

        [ActionName("EditeGovernorate")]
        [HttpPost]
        public async Task<IActionResult> EditeGovernoratePost(GovernorateDto governorate)
        {
            await _client.GovernoratePUTAsync(governorate);
            return RedirectToAction("Index");
        }
    }
}
