using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Services.Base;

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
