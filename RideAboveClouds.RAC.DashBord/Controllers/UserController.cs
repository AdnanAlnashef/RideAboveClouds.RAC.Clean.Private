using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    //[AuthorizeRole("Administrator")]
    public class UserController : BaseController
    {
        private readonly IClient _client;

        public UserController(IClient client)
        {
            _client = client;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _client.UserAllAsync();
            return View(users);
        }
    }
}
