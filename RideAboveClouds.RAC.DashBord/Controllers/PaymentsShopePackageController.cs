using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator", "PaymentPoint")]
    public class PaymentsShopePackageController : Controller
    {
        private readonly IClient _client;

        public PaymentsShopePackageController(IClient client)
        {
            _client = client;
        }

        public async Task<IActionResult> Index()
        {
            var shopePackages = await _client.GetAllShopePackageAsync();
            return View(shopePackages);
        }

        [HttpGet]
        public async Task<IActionResult> Payment(string paymentpointid, int userid, Guid code)
        {
            var userDto = await _client.GetByApplicationUserIdAsync(paymentpointid);
            var paymentPoint = await _client.GetPaymentPointByUserIdAsync(userDto.Id);

            var createPayments = new CreatePaymentsInPaymentPointDto
            {
                PaymentPointId = paymentPoint.Id,
                UserId = userid,
                ConfirmationCode = code
            };

            await _client.PaymentForShopePackageAsync(createPayments);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ShowDetails(int id)
        {
            var package = await _client.ShopePackageGETAsync(id);

            return View(package);
        }
    }
}
