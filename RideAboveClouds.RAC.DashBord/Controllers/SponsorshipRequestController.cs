using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Helpers;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator", "Company")]
    public class SponsorshipRequestController : Controller
    {
        private readonly IClient _client;
        private readonly TokenHelper _tokenHelper;

        public SponsorshipRequestController(IClient client, TokenHelper tokenHelper)
        {
            _client = client;
            _tokenHelper = tokenHelper;
        }

        public async Task<IActionResult> Index()
        {
            var sponsorshipRequests = await _client.SponsorshipRequestAllAsync();
            return View(sponsorshipRequests);
        }

        public async Task<IActionResult> ChangeStatus(int id, bool status)
        {
            if (_tokenHelper.GetRole() == "Company")
            {
                return Unauthorized();
            }
            await _client.SponsorshipRequestPATCHAsync(id, status);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (_tokenHelper.GetRole() == "Company")
            {
                return Unauthorized();
            }
            await _client.SponsorshipRequestDELETEAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateRequest(int id)
        {
            if (_tokenHelper.GetRole() == "Company")
            {
                return Unauthorized();
            }
            var request = await _client.SponsorshipRequestGETAsync(id);

            ViewBag.Request = request;

            return View(new UpdateSponsorshipRequestDto
            {
                Id = request.Id,
                TripId = request.TripId,
                AdminId = request.AdminId,
                SponsoringCompanyId = request.SponsoringCompanyId,
                SponsorshipLevel = request.SponsorshipLevel,
                Cost = request.Cost,
                Status = request.Status,
                PaymentStatus = request.PaymentStatus,
                ReasonForReject = request.ReasonForReject
            });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateRequest(UpdateSponsorshipRequestDto dto)
        {
            if (_tokenHelper.GetRole() == "Company")
            {
                return Unauthorized();
            }
            await _client.SponsorshipRequestPUTAsync(dto);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ShowDetails(int id)
        {
            var request = await _client.SponsorshipRequestGETAsync(id);
            return View(request);
        }
    }
}
