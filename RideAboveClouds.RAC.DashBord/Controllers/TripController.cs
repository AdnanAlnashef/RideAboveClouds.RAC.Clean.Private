using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Helpers;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    public class TripController : Controller
    {
        private readonly IClient _client;
        private readonly TokenHelper _tokenHelper;

        public TripController(IClient client, TokenHelper tokenHelper)
        {
            _tokenHelper = tokenHelper;
            _client = client;
        }

        public async Task<IActionResult> Index()
        {
            var trips = await _client.TripAllAsync();
            var users = await _client.UserAllAsync();

            foreach (var trip in trips)
            {
                trip.User = users.FirstOrDefault(u => u.Id == trip.OrginatorId);
            }

            return View(trips);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteTrip(int id)
        {
            await _client.TripDELETEAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> EditTrip(int id)
        {
            ViewBag.Users = await _client.GetAllUsersByGovernorateAsync(_tokenHelper.GetUserId(), "Supervisor");
            ViewBag.Tracks = await _client.TrackAllAsync();
            var trip = await _client.TripGETAsync(id);
            var tripUpd = new UpdateTripDto
            {
                Id = trip.Id,
                ConfirmationCode = trip.ConfirmationCode,
                Status = trip.Status,
                RangeRiders = trip.RangeRiders,
                Cost = trip.Cost,
                DateTime = trip.DateTime,
                OriginatorId = trip.OrginatorId,
                TrackId = trip.TrackId,
                TripType = trip.TripType
            };

            return View(tripUpd);
        }

        [HttpPost]
        public async Task<IActionResult> EditTrip(UpdateTripDto trip)
        {
            ViewBag.Users = await _client.GetAllUsersByGovernorateAsync(_tokenHelper.GetUserId(), "Supervisor");
            ViewBag.Tracks = await _client.TrackAllAsync();
            await _client.TripPUTAsync(trip);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> AddTrip()
        {
            var isSupervisor = _tokenHelper.GetRole() == "Supervisor";
            ViewBag.IsSupervisor = isSupervisor;
            ViewBag.Users = await _client.GetAllUsersByGovernorateAsync(_tokenHelper.GetUserId(), "Supervisor");
            ViewBag.Tracks = await _client.TrackAllAsync();

            var trip = new CreateTripDto();
            if (isSupervisor)
            {
                var user = await _client.GetByApplicationUserIdAsync(_tokenHelper.GetUserId());
                trip.OrginatorId = user.Id;
                trip.Status = false;
            }

            return View(trip);
        }

        [HttpPost]
        public async Task<IActionResult> AddTrip(CreateTripDto trip)
        {
            var isSupervisor = _tokenHelper.GetRole() == "Supervisor";
            if (isSupervisor)
            {
                var user = await _client.GetByApplicationUserIdAsync(_tokenHelper.GetUserId());
                trip.OrginatorId = user.Id;
                trip.Status = false;
            }

            ViewBag.IsSupervisor = isSupervisor;
            ViewBag.Users = await _client.GetAllUsersByGovernorateAsync(_tokenHelper.GetUserId(), "Supervisor");
            ViewBag.Tracks = await _client.TrackAllAsync();
            await _client.TripPOSTAsync(trip);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> AccepteTrip(int id, bool status)
        {
            await _client.ChangeTripStatusAsync(id, status);
            return RedirectToAction("Index");
        }
    }
}
