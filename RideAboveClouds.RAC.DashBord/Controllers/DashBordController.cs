using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Helpers;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    //[AuthorizeRole("SuperAdmin", "Administrator", "Supervisor")]
    public class DashBordController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
