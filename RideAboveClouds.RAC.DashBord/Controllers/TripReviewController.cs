using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Helpers;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator")]
    public class TripReviewController : Controller
    {
        private readonly IClient _client;
        private readonly TokenHelper _tokenHelper;

        public TripReviewController(IClient client, TokenHelper tokenHelper)
        {
            _client = client;
            _tokenHelper = tokenHelper;
        }

        public async Task<IActionResult> Index()
        {
            var reviews = await _client.TripReviewAllAsync();
            var users = await _client.UserAllAsync();

            foreach (var review in reviews)
            {
                if (review.Trip != null && review.Trip.User == null)
                {
                    review.Trip.User = users.FirstOrDefault(u => u.Id == review.Trip.OrginatorId);
                }
                if (review.Subscriber == null)
                {
                    review.Subscriber = users.FirstOrDefault(u => u.Id == review.SubscriberId);
                }
            }

            var role = _tokenHelper.GetRole();

            if (role == "Administrator")
            {
                var applicationUserId = _tokenHelper.GetUserId();
                if (!string.IsNullOrEmpty(applicationUserId))
                {
                    var userRef = await _client.GetByApplicationUserIdAsync(applicationUserId);
                    if (userRef != null)
                    {
                        var adminDetails = await _client.UserGETAsync(userRef.Id);
                        if (adminDetails != null)
                        {
                            reviews = reviews.Where(r =>
                                r.Trip != null &&
                                r.Trip.User != null &&
                                r.Trip.User.GovernorateId == adminDetails.GovernorateId).ToList();
                        }
                    }
                }
            }

            ViewBag.TotalReviews = reviews.Count;
            ViewBag.AverageRating = reviews.Any()
                ? Math.Round(reviews.Average(r => r.StarsNumber), 2)
                : 0;
            ViewBag.FiveStarCount = reviews.Count(r => r.StarsNumber == 5);
            ViewBag.OneStarCount = reviews.Count(r => r.StarsNumber == 1);

            return View(reviews);
        }
    }
}
