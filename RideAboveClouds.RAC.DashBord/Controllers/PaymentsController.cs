using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Services.Base;
using RideAboveClouds.RAC.DashBord.ViewModels;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator")]
    public class PaymentsController : Controller
    {
        private readonly IClient _client;

        public PaymentsController(IClient client)
        {
            _client = client;
        }

        public async Task<IActionResult> Index()
        {
            var riderTask = _client.RiderPackageAllAsync();
            var shopTask = _client.ShopePackageAllAsync();
            var tripTask = _client.SubscriptionTripAllAsync();
            var ridersUserTask = _client.UserAllAsync("Rider");

            await Task.WhenAll(riderTask, shopTask, tripTask, ridersUserTask);

            var riderPackages = riderTask.Result ?? new List<RiderPackageDto>();
            var shopPackages = shopTask.Result ?? new List<ShopePackageDto>();
            var tripSubscriptions = tripTask.Result ?? new List<SubscriptionTripDto>();

            var ridersList = ridersUserTask.Result ?? new List<UserDto>();

            var ridersDict = ridersList
                .Where(r => !string.IsNullOrEmpty(r.ApplicationUserId))
                .GroupBy(r => r.ApplicationUserId)
                .ToDictionary(g => g.Key, g => g.First());

            foreach (var pkg in riderPackages)
            {
                if (pkg.Rider != null && !string.IsNullOrEmpty(pkg.Rider.ApplicationUserId) && 
                    ridersDict.TryGetValue(pkg.Rider.ApplicationUserId, out var riderDetail))
                {
                    pkg.Rider.FirstName = riderDetail.FirstName;
                    pkg.Rider.LastName = riderDetail.LastName;
                    pkg.Rider.Email = riderDetail.Email;
                    pkg.Rider.PhotoUrl = riderDetail.PhotoUrl;
                    pkg.Rider.DisplayName = riderDetail.DisplayName;
                }
            }

            foreach (var sub in tripSubscriptions)
            {
                if (sub.Subscriber != null && !string.IsNullOrEmpty(sub.Subscriber.ApplicationUserId) && 
                    ridersDict.TryGetValue(sub.Subscriber.ApplicationUserId, out var riderDetail))
                {
                    sub.Subscriber.FirstName = riderDetail.FirstName;
                    sub.Subscriber.LastName = riderDetail.LastName;
                    sub.Subscriber.Email = riderDetail.Email;
                    sub.Subscriber.PhotoUrl = riderDetail.PhotoUrl;
                    sub.Subscriber.DisplayName = riderDetail.DisplayName;
                }
            }

            var viewModel = new PaymentsViewModel
            {
                RiderPackages = riderPackages,
                ShopPackages = shopPackages,
                TripSubscriptions = tripSubscriptions
            };

            return View(viewModel);
        }
    }
}
