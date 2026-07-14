using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator")]
    public class TripRequestController : Controller
    {
        private readonly IClient _client;

        public TripRequestController(IClient client)
        {
            _client = client;
        }

        public async Task<IActionResult> Index()
        {
            var tripRequests = await _client.TripRequestAllAsync();
            return View(tripRequests);
        }

        public async Task<IActionResult> ChangeStatus(int id, bool status)
        {
            await _client.TripRequestPATCHAsync(id, status);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _client.TripRequestDELETEAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateRequest(int id)
        {
            var request = await _client.TripRequestGETAsync(id);

            ViewBag.Request = request;

            return View(new UpdateTripRequestDto
            {
                Id = request.Id,
                TripId = request.TripId,
                AdminId = request.AdminId,
                Status = false,
                ReasonForReject = request.ReasonForReject
            });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateRequest(UpdateTripRequestDto dto)
        {
            await _client.TripRequestPUTAsync(dto);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ShowDetails(int id)
        {
            var request = await _client.TripRequestGETAsync(id);
            return View(request);
        }
    }
}
