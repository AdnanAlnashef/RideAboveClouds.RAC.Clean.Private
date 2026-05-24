using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    public class ShopeController : Controller
    {
        private readonly IClient _client;

        public ShopeController(IClient client)
        {
            _client = client;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
