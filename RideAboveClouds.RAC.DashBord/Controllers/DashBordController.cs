using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    //[AuthorizeRole("SuperAdmin", "Administrator", "Supervisor")]
    public class DashBordController : Controller
    {
        private readonly IClient _client;

        public DashBordController(IClient client)
        {
            _client = client; 
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Profile(string userId, string role)
        {
            var userDto = await _client.GetByApplicationUserIdAsync(userId);

            switch (role)
            {
                case "Administrator":
                    var user = await _client.UserGETAsync(userDto.Id);
                    return View(user);

                case "SuperAdmin":
                    var user1 = await _client.UserGETAsync(userDto.Id);
                    return View(user1);

                case "Supervisor":
                    var user2 = await _client.UserGETAsync(userDto.Id);
                    return View(user2);

                case "PaymentPoint":
                    var point = await _client.GetPaymentPointByUserIdAsync(userDto.Id);
                    return View(point);

                case "Company":
                    var company = await _client.GetCompanyByUserIdAsync(userDto.Id);
                    return View(company);
            }

            return RedirectToAction("Index");
        }
    }
}
