using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Helpers;
using RideAboveClouds.RAC.DashBord.Services.Base;
using RideAboveClouds.RAC.DashBord.Services.Layout;
using RideAboveClouds.RAC.DashBord.ViewModels;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    //[AuthorizeRole("SuperAdmin", "Administrator", "Supervisor")]
    public class DashBordController : Controller
    {
        private readonly IClient _client;
        private readonly IGlobalSearchService _searchService;
        private readonly TokenHelper _tokenHelper;

        public DashBordController(IClient client, IGlobalSearchService searchService, TokenHelper tokenHelper)
        {
            _client = client;
            _searchService = searchService;
            _tokenHelper = tokenHelper;
        }

        [HttpGet]
        public async Task<IActionResult> Search(string q)
        {
            var role = _tokenHelper.GetRole();
            if (string.IsNullOrEmpty(role))
                return Unauthorized();

            var results = await _searchService.SearchAsync(q ?? string.Empty, role);
            return Json(results);
        }

        public async Task<IActionResult> Index()
        {
            var model = await BuildDashboardAsync();
            return View(model);
        }

        private async Task<DashboardViewModel> BuildDashboardAsync()
        {
            var ridersTask = SafeFetch(() => _client.UserAllAsync("Rider"));
            var supervisorsTask = SafeFetch(() => _client.UserAllAsync("Supervisor"));
            var adminsTask = SafeFetch(() => _client.UserAllAsync("Administrator"));
            var companiesTask = SafeFetchUsersByRole("Company");
            var paymentPointUsersTask = SafeFetchUsersByRole("PaymentPoint");
            var paymentPointsTask = SafeFetch(() => _client.PaymentPointAllAsync());
            var tripsTask = SafeFetch(() => _client.TripAllAsync());
            var tracksTask = SafeFetch(() => _client.TrackAllAsync());
            var shopsTask = SafeFetch(() => _client.ShopeAllAsync());
            var governoratesTask = SafeFetch(() => _client.GovernorateAllAsync());
            var areasTask = SafeFetch(() => _client.AreaAllAsync());
            var tripRequestsTask = SafeFetch(() => _client.TripRequestAllAsync());
            var subscriptionsTask = SafeFetch(() => _client.SubscriptionTripAllAsync());
            var riderPackagesTask = SafeFetch(() => _client.RiderPackageAllAsync());
            var shopPackagesTask = SafeFetch(() => _client.ShopePackageAllAsync());
            var paymentsTask = SafeFetch(() => _client.ProccesPaymentAllAsync());

            await Task.WhenAll(
                ridersTask, supervisorsTask, adminsTask, companiesTask, paymentPointUsersTask,
                paymentPointsTask, tripsTask, tracksTask, shopsTask,
                governoratesTask, areasTask, tripRequestsTask, subscriptionsTask,
                riderPackagesTask, shopPackagesTask, paymentsTask);

            var riders = await ridersTask ?? new List<UserDto>();
            var supervisors = await supervisorsTask ?? new List<UserDto>();
            var admins = await adminsTask ?? new List<UserDto>();
            var companies = await companiesTask ?? new List<UserDto>();
            var paymentPointUsers = await paymentPointUsersTask ?? new List<UserDto>();
            var paymentPoints = await paymentPointsTask ?? new List<PaymentPointDto>();
            var trips = (await tripsTask ?? new List<TripDto>()).ToList();
            var tracks = await tracksTask ?? new List<TrackDto>();
            var shops = await shopsTask ?? new List<ShopeDto>();
            var governorates = await governoratesTask ?? new List<GovernorateDto>();
            var areas = await areasTask ?? new List<AreaDto>();
            var tripRequests = (await tripRequestsTask ?? new List<TripRequestDto>()).ToList();
            var subscriptions = (await subscriptionsTask ?? new List<SubscriptionTripDto>()).ToList();
            var riderPackages = await riderPackagesTask ?? new List<RiderPackageDto>();
            var shopPackages = await shopPackagesTask ?? new List<ShopePackageDto>();
            var payments = await paymentsTask ?? new List<ProccesPaymentDto>();

            var now = DateTimeOffset.UtcNow;
            var monthKeys = Enumerable.Range(0, 6)
                .Select(i => now.AddMonths(-5 + i))
                .ToList();

            return new DashboardViewModel
            {
                TotalRiders = riders.Count,
                TotalSupervisors = supervisors.Count,
                TotalAdmins = admins.Count,
                TotalCompanies = companies.Count,
                TotalUsers = riders.Count + supervisors.Count + admins.Count + companies.Count + paymentPointUsers.Count,
                TotalPaymentPoints = paymentPoints.Count,
                ActivePaymentPoints = paymentPoints.Count(p => p.IsActivePoint),
                TotalTrips = trips.Count,
                ActiveTrips = trips.Count(t => t.Status),
                TotalTracks = tracks.Count,
                TotalTrackDistanceKm = tracks.Sum(t => t.TotalDistance),
                TotalShops = shops.Count,
                TotalGovernorates = governorates.Count,
                TotalAreas = areas.Count,
                TripRequestsTotal = tripRequests.Count,
                TripRequestsApproved = tripRequests.Count(r => r.Status),
                TripRequestsPending = tripRequests.Count(r => !r.Status),
                SubscriptionsTotal = subscriptions.Count,
                SubscriptionsActive = subscriptions.Count(s => s.Status),
                RiderPackagesTotal = riderPackages.Count,
                ShopPackagesTotal = shopPackages.Count,
                TotalPaymentsRevenue = payments.Where(p => p.Status).Sum(p => p.PaidValue),
                TotalWalletBalance = paymentPoints.Sum(p => p.WalletBalance),
                AvgTripCost = trips.Count > 0 ? trips.Average(t => t.Cost) : 0,

                TripsByMonth = monthKeys.Select(m => new DashboardChartPoint
                {
                    Label = m.ToString("MMM yyyy"),
                    Value = trips.Count(t => t.DateTime.Year == m.Year && t.DateTime.Month == m.Month)
                }).ToList(),

                SubscriptionsByMonth = monthKeys.Select(m => new DashboardChartPoint
                {
                    Label = m.ToString("MMM yyyy"),
                    Value = subscriptions.Count(s =>
                        s.CreatedDate.HasValue &&
                        s.CreatedDate.Value.Year == m.Year &&
                        s.CreatedDate.Value.Month == m.Month)
                }).ToList(),

                TripsByType = trips
                    .GroupBy(t => string.IsNullOrWhiteSpace(t.TripType) ? "Unknown" : t.TripType)
                    .OrderByDescending(g => g.Count())
                    .Take(6)
                    .Select(g => new DashboardChartPoint { Label = g.Key, Value = g.Count() })
                    .ToList(),

                UsersByRole = new List<DashboardChartPoint>
                {
                    new() { Label = "Riders", I18nKey = "dashboard_role_riders", Value = riders.Count },
                    new() { Label = "Supervisors", I18nKey = "dashboard_role_supervisors", Value = supervisors.Count },
                    new() { Label = "Admins", I18nKey = "dashboard_role_admins", Value = admins.Count },
                    new() { Label = "Companies", I18nKey = "dashboard_role_companies", Value = companies.Count },
                    new() { Label = "Payment Points", I18nKey = "dashboard_role_payment_points", Value = paymentPointUsers.Count }
                },

                TripRequestStatus = new List<DashboardChartPoint>
                {
                    new() { Label = "Approved", I18nKey = "dashboard_request_approved", Value = tripRequests.Count(r => r.Status) },
                    new() { Label = "Pending", I18nKey = "dashboard_request_pending", Value = tripRequests.Count(r => !r.Status) }
                },

                RecentTrips = trips
                    .OrderByDescending(t => t.DateTime)
                    .Take(5)
                    .Select(t => new DashboardRecentTrip
                    {
                        Id = t.Id,
                        TripType = t.TripType ?? "—",
                        DateTime = t.DateTime,
                        Status = t.Status,
                        RangeRiders = t.RangeRiders,
                        Cost = t.Cost,
                        TrackRoute = FormatTrackRoute(t.Track)
                    })
                    .ToList(),

                RecentTripRequests = tripRequests
                    .OrderByDescending(r => r.Id)
                    .Take(5)
                    .Select(r => new DashboardRecentRequest
                    {
                        Id = r.Id,
                        Status = r.Status,
                        TripType = r.Trip?.TripType ?? "—",
                        AdminName = r.Admin != null
                            ? $"{r.Admin.FirstName} {r.Admin.LastName}".Trim()
                            : "—"
                    })
                    .ToList()
            };
        }

        private static string FormatTrackRoute(TrackDto? track)
        {
            if (track == null) return "—";
            var start = track.StartingPoint?.Name ?? "—";
            var end = track.EndingPoint?.Name ?? "—";
            return $"{start} → {end}";
        }

        private async Task<ICollection<UserDto>?> SafeFetchUsersByRole(string role)
        {
            try
            {
                return await _client.UserAllAsync(role);
            }
            catch
            {
                return new List<UserDto>();
            }
        }

        private static async Task<T?> SafeFetch<T>(Func<Task<T>> fetch) where T : class
        {
            try
            {
                return await fetch();
            }
            catch
            {
                return null;
            }
        }

        [HttpGet]
        public async Task<IActionResult> Profile(string userId, string role)
        {
            if (role == "SuperAdmin")
                return RedirectToAction("Index");

            var userDto = await _client.GetByApplicationUserIdAsync(userId);

            switch (role)
            {
                case "Administrator":
                    var user = await _client.UserGETAsync(userDto.Id);
                    return View(user);

                case "Supervisor":
                    var user2 = await _client.UserGETAsync(userDto.Id);
                    return View(user2);

                case "PaymentPoint":
                    var point = await _client.GetPaymentPointByUserIdAsync(userDto.Id);
                    return View(point);

                case "Company":
                    var company = await _client.GetCompanyByUserIdAsync(userDto.Id);
                    return View(company);
            }

            return RedirectToAction("Index");
        }
    }
}
