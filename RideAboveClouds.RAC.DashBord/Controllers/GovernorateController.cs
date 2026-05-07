using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RideAboveClouds.RAC.DashBord.Services.Base;
using RideAboveClouds.RAC.Domain;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    public class GovernorateController : Controller
    {
        private readonly IClient _client;

        public GovernorateController(IClient client)
        {
            _client = client;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var govs = _client.GovernorateAsync();
            ViewBag.Governorates = govs;
            return View();
        }
    }
}
