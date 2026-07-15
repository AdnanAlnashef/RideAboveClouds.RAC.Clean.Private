using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Helpers;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator", "Supervisor", "Company")]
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
            var role = _tokenHelper.GetRole();
            var isSupervisor = role == "Supervisor" || role == "Company";
            var isCompany = role == "Company";
            var isAdmin = role == "Administrator" || role == "SuperAdmin";

            ViewBag.IsSupervisor = isSupervisor;
            ViewBag.IsCompany = isCompany;
            ViewBag.IsAdmin = isAdmin;

            var trip = await _client.TripGETAsync(id);

            if (isSupervisor)
            {
                var currentUser = await _client.GetByApplicationUserIdAsync(_tokenHelper.GetUserId());
                if (trip.OrginatorId != currentUser.Id || trip.Status)
                {
                    return Unauthorized();
                }
            }

            if (isAdmin)
            {
                var supervisors = await _client.GetAllUsersByGovernorateAsync(_tokenHelper.GetUserId(), "Supervisor");
                var companies = await _client.GetAllUsersByGovernorateAsync(_tokenHelper.GetUserId(), "Company");
                ViewBag.Users = supervisors.Concat(companies).ToList();
                ViewBag.CompanyUserIds = companies.Select(u => u.Id).ToList();
            }
            else
            {
                ViewBag.Users = await _client.GetAllUsersByGovernorateAsync(_tokenHelper.GetUserId(), "Supervisor");
                ViewBag.CompanyUserIds = new List<int>();
            }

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
            var role = _tokenHelper.GetRole();
            var isSupervisor = role == "Supervisor" || role == "Company";
            var isCompany = role == "Company";
            var isAdmin = role == "Administrator" || role == "SuperAdmin";

            ViewBag.IsSupervisor = isSupervisor;
            ViewBag.IsCompany = isCompany;
            ViewBag.IsAdmin = isAdmin;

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

            if (isAdmin)
            {
                var supervisors = await _client.GetAllUsersByGovernorateAsync(_tokenHelper.GetUserId(), "Supervisor");
                var companies = await _client.GetAllUsersByGovernorateAsync(_tokenHelper.GetUserId(), "Company");
                ViewBag.Users = supervisors.Concat(companies).ToList();
                ViewBag.CompanyUserIds = companies.Select(u => u.Id).ToList();
            }
            else
            {
                ViewBag.Users = await _client.GetAllUsersByGovernorateAsync(_tokenHelper.GetUserId(), "Supervisor");
                ViewBag.CompanyUserIds = new List<int>();
            }

            ViewBag.Tracks = await _client.TrackAllAsync();
            await _client.TripPUTAsync(trip);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> AddTrip()
        {
            var role = _tokenHelper.GetRole();
            var isSupervisor = role == "Supervisor" || role == "Company";
            var isCompany = role == "Company";
            var isAdmin = role == "Administrator" || role == "SuperAdmin";

            ViewBag.IsSupervisor = isSupervisor;
            ViewBag.IsCompany = isCompany;
            ViewBag.IsAdmin = isAdmin;
            ViewBag.Tracks = await _client.TrackAllAsync();

            if (isSupervisor)
            {
                ViewBag.Users = await _client.GetAllUsersByGovernorateAsync(_tokenHelper.GetUserId(), "Supervisor");
                ViewBag.CompanyUserIds = new List<int>();
            }
            else
            {
                var supervisors = await _client.GetAllUsersByGovernorateAsync(_tokenHelper.GetUserId(), "Supervisor");
                var companies = await _client.GetAllUsersByGovernorateAsync(_tokenHelper.GetUserId(), "Company");
                ViewBag.Users = supervisors.Concat(companies).ToList();
                ViewBag.CompanyUserIds = companies.Select(u => u.Id).ToList();
            }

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
        public async Task<IActionResult> AddTrip(CreateTripDto trip, SponsorshipLevel? sponsorshipLevel)
        {
            var role = _tokenHelper.GetRole();
            var isSupervisor = role == "Supervisor" || role == "Company";
            var isCompany = role == "Company";
            var isAdmin = role == "Administrator" || role == "SuperAdmin";

            if (isSupervisor)
            {
                var user = await _client.GetByApplicationUserIdAsync(_tokenHelper.GetUserId());
                trip.OrginatorId = user.Id;
                trip.Status = false;
            }

            ViewBag.IsSupervisor = isSupervisor;
            ViewBag.IsCompany = isCompany;
            ViewBag.IsAdmin = isAdmin;
            ViewBag.Tracks = await _client.TrackAllAsync();

            if (isSupervisor)
            {
                ViewBag.Users = await _client.GetAllUsersByGovernorateAsync(_tokenHelper.GetUserId(), "Supervisor");
                ViewBag.CompanyUserIds = new List<int>();
            }
            else
            {
                var supervisors = await _client.GetAllUsersByGovernorateAsync(_tokenHelper.GetUserId(), "Supervisor");
                var companies = await _client.GetAllUsersByGovernorateAsync(_tokenHelper.GetUserId(), "Company");
                ViewBag.Users = supervisors.Concat(companies).ToList();
                ViewBag.CompanyUserIds = companies.Select(u => u.Id).ToList();
            }

            await _client.TripPOSTAsync(sponsorshipLevel, trip);
            return RedirectToAction("Index");
        }


    }
}
