using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator", "PaymentPoint")]
    public class PaymentsSponsorshipTripController : Controller
    {
        private readonly IClient _client;

        public PaymentsSponsorshipTripController(IClient client)
        {
            _client = client;
        }

        public async Task<IActionResult> Index()
        {
            var sponsorshipRequests = await _client.GetAllSponsorshipRequestAsync();
            return View(sponsorshipRequests);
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

            await _client.PaymentForSponsorshipTripAsync(createPayments);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ShowDetails(int id)
        {
            var spnosorshipRequest = await _client.SponsorshipRequestGETAsync(id);

            return View(spnosorshipRequest);
        }
    }
}
