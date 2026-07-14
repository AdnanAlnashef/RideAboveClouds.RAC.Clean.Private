using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator", "PaymentPoint")]
    public class PaymentsSubscriptionTrip : Controller
    {
        private readonly IClient _client;

        public PaymentsSubscriptionTrip(IClient client)
        {
            _client = client;
        }

        public async Task<IActionResult> Index()
        {
            var subscriptionsTrip = await _client.GetAllSubscriptionsTripAsync();
            return View(subscriptionsTrip);
        }

        [HttpGet]
        public async Task<IActionResult> Payment(string paymentpointid, int userId, Guid code)
        {
            var userDto = await _client.GetByApplicationUserIdAsync(paymentpointid);
            var paymentPoint = await _client.GetPaymentPointByUserIdAsync(userDto.Id);

            var createPayment = new CreatePaymentsInPaymentPointDto
            {
                PaymentPointId = paymentPoint.Id,
                UserId = userId,
                ConfirmationCode = code
            };

            await _client.PaymentForTripAsync(createPayment);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ShowDetails(int id)
        {
            var subscriptionTrip = await _client.SubscriptionTripGETAsync(id);

            return View(subscriptionTrip);
        }
    }
}
