using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    public class AreaController : Controller
    {
        private readonly IClient _client;

        public AreaController(IClient client)
        {
            _client = client;
        }

        public async Task<IActionResult> Index(int? governorateId)
        {
            var areas = await _client.AreaAllAsync();
            
            if (governorateId.HasValue)
            {
                areas = areas.Where(a => a.GovernorateId == governorateId.Value).ToList();
            }
            
            ViewBag.Governorates = await _client.GovernorateAllAsync();
            ViewBag.SelectedGovernorateId = governorateId;
            
            return View(areas);
        }

        [HttpGet]
        public async Task<IActionResult> AddArea()
        {
            ViewBag.Governorates = await _client.GovernorateAllAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddArea(CreateAreaDto area)
        {
            ViewBag.Governorates = await _client.GovernorateAllAsync();
            await _client.AreaPOSTAsync(area);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> DeleteArea(int id)
        {
            await _client.AreaDELETEAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> EditeArea(int id)
        {
            ViewBag.Governorates = await _client.GovernorateAllAsync();
            var area = await _client.AreaGETAsync(id);
            return View(area);
        }

        [ActionName("EditeArea")]
        [HttpPost]
        public async Task<IActionResult> EditeAreaPost(AreaDto area)
        {
            ViewBag.Governorates = await _client.GovernorateAllAsync();
            await _client.AreaPUTAsync(area);
            return RedirectToAction("Index");
        }
    }
}
