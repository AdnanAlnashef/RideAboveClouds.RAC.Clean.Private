using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    public class PaymentsRiderPackageController : Controller
    {
        private readonly IClient _client;

        public PaymentsRiderPackageController(IClient client)
        {
            _client = client;
        }

        public async Task<IActionResult> Index()
        {
            var pakcages = await _client.RiderPackageAllAsync();

            return View(pakcages);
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

            await _client.PaymentForRiderPackageAsync(createPayments);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ShowDetails(int id)
        {
            var package = await _client.RiderPackageGETAsync(id);

            return View(package);
        }
    }
}
