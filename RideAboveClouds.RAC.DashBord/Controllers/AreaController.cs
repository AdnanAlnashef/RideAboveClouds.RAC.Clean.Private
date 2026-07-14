using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Helpers;
using RideAboveClouds.RAC.DashBord.Services.Base;
using System.Linq;
using System.Threading.Tasks;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator")]
    public class AreaController : Controller
    {
        private readonly IClient _client;
        private readonly TokenHelper _tokenHelper;

        public AreaController(IClient client, TokenHelper tokenHelper)
        {
            _client = client;
            _tokenHelper = tokenHelper;
        }

        public async Task<IActionResult> Index(int? governorateId)
        {
            var areas = await _client.AreaAllAsync();
            var governorates = await _client.GovernorateAllAsync();
            
            var role = _tokenHelper.GetRole();
            if (role == "Administrator")
            {
                var adminUser = await _client.GetByApplicationUserIdAsync(_tokenHelper.GetUserId());
                governorateId = adminUser.GovernorateId;
                areas = areas.Where(a => a.GovernorateId == adminUser.GovernorateId).ToList();
                governorates = governorates.Where(g => g.Id == adminUser.GovernorateId).ToList();
            }
            else if (governorateId.HasValue)
            {
                areas = areas.Where(a => a.GovernorateId == governorateId.Value).ToList();
            }
            
            ViewBag.Governorates = governorates;
            ViewBag.SelectedGovernorateId = governorateId;
            
            return View(areas);
        }

        [HttpGet]
        public async Task<IActionResult> AddArea()
        {
            var governorates = await _client.GovernorateAllAsync();
            var role = _tokenHelper.GetRole();
            if (role == "Administrator")
            {
                var adminUser = await _client.GetByApplicationUserIdAsync(_tokenHelper.GetUserId());
                governorates = governorates.Where(g => g.Id == adminUser.GovernorateId).ToList();
            }
            ViewBag.Governorates = governorates;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddArea(CreateAreaDto area)
        {
            var role = _tokenHelper.GetRole();
            if (role == "Administrator")
            {
                var adminUser = await _client.GetByApplicationUserIdAsync(_tokenHelper.GetUserId());
                area.GovernorateId = adminUser.GovernorateId;
            }
            await _client.AreaPOSTAsync(area);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> DeleteArea(int id)
        {
            var role = _tokenHelper.GetRole();
            if (role == "Administrator")
            {
                var adminUser = await _client.GetByApplicationUserIdAsync(_tokenHelper.GetUserId());
                var area = await _client.AreaGETAsync(id);
                if (area.GovernorateId != adminUser.GovernorateId)
                {
                    return Unauthorized();
                }
            }
            await _client.AreaDELETEAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> EditeArea(int id)
        {
            var area = await _client.AreaGETAsync(id);
            var governorates = await _client.GovernorateAllAsync();
            var role = _tokenHelper.GetRole();
            if (role == "Administrator")
            {
                var adminUser = await _client.GetByApplicationUserIdAsync(_tokenHelper.GetUserId());
                if (area.GovernorateId != adminUser.GovernorateId)
                {
                    return Unauthorized();
                }
                governorates = governorates.Where(g => g.Id == adminUser.GovernorateId).ToList();
            }
            ViewBag.Governorates = governorates;
            return View(area);
        }

        [ActionName("EditeArea")]
        [HttpPost]
        public async Task<IActionResult> EditeAreaPost(AreaDto area)
        {
            var role = _tokenHelper.GetRole();
            if (role == "Administrator")
            {
                var adminUser = await _client.GetByApplicationUserIdAsync(_tokenHelper.GetUserId());
                area.GovernorateId = adminUser.GovernorateId;
            }
            await _client.AreaPUTAsync(area);
            return RedirectToAction("Index");
        }
    }
}
