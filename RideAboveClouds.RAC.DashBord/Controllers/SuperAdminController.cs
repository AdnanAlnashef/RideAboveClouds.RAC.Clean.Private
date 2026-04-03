using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin")]
    public class SuperAdminController : BaseController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
