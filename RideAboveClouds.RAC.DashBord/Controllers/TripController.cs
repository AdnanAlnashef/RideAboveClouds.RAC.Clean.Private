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

            var role = _tokenHelper.GetRole();
            var isSupervisor = role == "Supervisor" || role == "Company";
            ViewBag.IsSupervisor = isSupervisor;

            UserDto currentUser = null;
            if (isSupervisor || role == "Administrator")
            {
                currentUser = await _client.GetByApplicationUserIdAsync(_tokenHelper.GetUserId());
                if (isSupervisor)
                {
                    ViewBag.CurrentUserId = currentUser.Id;
                }
            }

            foreach (var trip in trips)
            {
                trip.User = users.FirstOrDefault(u => u.Id == trip.OrginatorId);
            }

            // Filter trips by Governorate if role is Supervisor or Administrator
            if (currentUser != null)
            {
                trips = trips.Where(t => t.User != null && t.User.GovernorateId == currentUser.GovernorateId).ToList();
            }

            return View(trips);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteTrip(int id)
        {
            var isSupervisor = _tokenHelper.GetRole() == "Supervisor" || _tokenHelper.GetRole() == "Company";
            if (isSupervisor)
            {
                var currentUser = await _client.GetByApplicationUserIdAsync(_tokenHelper.GetUserId());
                var trip = await _client.TripGETAsync(id);
                if (trip.OrginatorId != currentUser.Id || trip.Status)
                {
                    return Unauthorized();
                }
            }

            await _client.TripDELETEAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> EditTrip(int id)
        {
            var isSupervisor = _tokenHelper.GetRole() == "Supervisor" || _tokenHelper.GetRole() == "Company";
            var trip = await _client.TripGETAsync(id);

            if (isSupervisor)
            {
                var currentUser = await _client.GetByApplicationUserIdAsync(_tokenHelper.GetUserId());
                if (trip.OrginatorId != currentUser.Id || trip.Status)
                {
                    return Unauthorized();
                }
            }

            ViewBag.Users = await _client.GetAllUsersByGovernorateAsync(_tokenHelper.GetUserId(), "Supervisor");
            ViewBag.Tracks = await _client.TrackAllAsync();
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
            var isSupervisor = _tokenHelper.GetRole() == "Supervisor" || _tokenHelper.GetRole() == "Company";
            if (isSupervisor)
            {
                var currentUser = await _client.GetByApplicationUserIdAsync(_tokenHelper.GetUserId());
                var existingTrip = await _client.TripGETAsync(trip.Id);
                if (existingTrip.OrginatorId != currentUser.Id || existingTrip.Status)
                {
                    return Unauthorized();
                }
                trip.OriginatorId = currentUser.Id;
                trip.Status = false;
            }

            ViewBag.Users = await _client.GetAllUsersByGovernorateAsync(_tokenHelper.GetUserId(), "Supervisor");
            ViewBag.Tracks = await _client.TrackAllAsync();
            await _client.TripPUTAsync(trip);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> AddTrip()
        {
            var isSupervisor = _tokenHelper.GetRole() == "Supervisor" || _tokenHelper.GetRole() == "Company";
            ViewBag.IsSupervisor = isSupervisor;
            ViewBag.IsCompany = _tokenHelper.GetRole() == "Company";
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
            var isSupervisor = _tokenHelper.GetRole() == "Supervisor" || _tokenHelper.GetRole() == "Company";
            if (isSupervisor)
            {
                var user = await _client.GetByApplicationUserIdAsync(_tokenHelper.GetUserId());
                trip.OrginatorId = user.Id;
                trip.Status = false;
            }

            ViewBag.IsSupervisor = isSupervisor;
            ViewBag.IsCompany = _tokenHelper.GetRole() == "Company";
            ViewBag.Users = await _client.GetAllUsersByGovernorateAsync(_tokenHelper.GetUserId(), "Supervisor");
            ViewBag.Tracks = await _client.TrackAllAsync();
            await _client.TripPOSTAsync(null, trip);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> AccepteTrip(int id, bool status)
        {
            var isSupervisor = _tokenHelper.GetRole() == "Supervisor" || _tokenHelper.GetRole() == "Company";
            if (isSupervisor)
            {
                return Unauthorized();
            }

            await _client.ChangeTripStatusAsync(id, status);
            return RedirectToAction("Index");
        }
    }
}
