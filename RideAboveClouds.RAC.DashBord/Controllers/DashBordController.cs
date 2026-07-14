using Microsoft.AspNetCore.Mvc;
using RideAboveClouds.RAC.DashBord.Attributes;
using RideAboveClouds.RAC.DashBord.Helpers;
using RideAboveClouds.RAC.DashBord.Services.Base;
using RideAboveClouds.RAC.DashBord.Services.Layout;
using RideAboveClouds.RAC.DashBord.ViewModels;

namespace RideAboveClouds.RAC.DashBord.Controllers
{
    [AuthorizeRole("SuperAdmin", "Administrator", "Supervisor", "PaymentPoint", "Company")]
    public class DashBordController : Controller
    {
        private readonly IClient _client;
        private readonly IGlobalSearchService _searchService;
        private readonly TokenHelper _tokenHelper;

        public DashBordController(IClient client, IGlobalSearchService searchService,
            TokenHelper tokenHelper)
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
            var role = _tokenHelper.GetRole();
            var model = role switch
            {
                "SuperAdmin" or "Administrator" => await BuildAdminDashboardAsync(),
                "Supervisor" => await BuildSupervisorDashboardAsync(),
                "PaymentPoint" => await BuildPaymentPointDashboardAsync(),
                "Company" => await BuildCompanyDashboardAsync(),
                _ => await BuildAdminDashboardAsync()
            };
            return View(model);
        }

        private async Task<DashboardViewModel> BuildAdminDashboardAsync()
        {
            var stats = await _client.AdminAsync();
            if (stats == null)
                return new DashboardViewModel { Scope = DashboardScope.Admin };

            return new DashboardViewModel
            {
                Scope = DashboardScope.Admin,
                TitleI18nKey = "dashboard_title",
                SubtitleI18nKey = "dashboard_subtitle",
                TotalRiders = stats.TotalRiders,
                TotalSupervisors = stats.TotalSupervisors,
                TotalAdmins = stats.TotalAdmins,
                TotalCompanies = stats.TotalCompanies,
                TotalUsers = stats.TotalUsers,
                TotalPaymentPoints = stats.TotalPaymentPoints,
                ActivePaymentPoints = stats.ActivePaymentPoints,
                TotalTrips = stats.TotalTrips,
                ActiveTrips = stats.ActiveTrips,
                TotalTracks = stats.TotalTracks,
                TotalTrackDistanceKm = stats.TotalTrackDistanceKm,
                TotalShops = stats.TotalShops,
                TotalGovernorates = stats.TotalGovernorates,
                TotalAreas = stats.TotalAreas,
                TripRequestsTotal = stats.TripRequestsTotal,
                TripRequestsApproved = stats.TripRequestsApproved,
                TripRequestsPending = stats.TripRequestsPending,
                SubscriptionsTotal = stats.SubscriptionsTotal,
                SubscriptionsActive = stats.SubscriptionsActive,
                RiderPackagesTotal = stats.RiderPackagesTotal,
                ShopPackagesTotal = stats.ShopPackagesTotal,
                TotalPaymentsRevenue = stats.TotalPaymentsRevenue,
                TotalWalletBalance = stats.TotalWalletBalance,
                AvgTripCost = stats.AvgTripCost,

                TripRequestStatus = new List<DashboardChartPoint>
                {
                    new() { Label = "Approved", I18nKey = "dashboard_request_approved", Value = stats.TripRequestsApproved },
                    new() { Label = "Pending", I18nKey = "dashboard_request_pending", Value = stats.TripRequestsPending }
                },

                RecentTrips = stats.RecentTrips.Select(t => new DashboardRecentTrip
                {
                    Id = t.Id,
                    TripType = t.TripType,
                    DateTime = t.DateTime,
                    Status = t.Status,
                    RangeRiders = t.RangeRiders,
                    Cost = t.Cost,
                    TrackRoute = t.TrackRoute
                }).ToList(),

                RecentTripRequests = stats.RecentTripRequests.Select(r => new DashboardRecentRequest
                {
                    Id = r.Id,
                    Status = r.Status,
                    TripType = r.TripType,
                    AdminName = r.AdminName
                }).ToList()
            };
        }

        private async Task<DashboardViewModel> BuildSupervisorDashboardAsync()
        {
            var appUserId = _tokenHelper.GetUserId();
            var stats = await _client.SupervisorAsync(appUserId);
            if (stats == null)
                return new DashboardViewModel { Scope = DashboardScope.Supervisor };

            return new DashboardViewModel
            {
                Scope = DashboardScope.Supervisor,
                TitleI18nKey = "dashboard_supervisor_title",
                SubtitleI18nKey = "dashboard_supervisor_subtitle",
                MyTrips = stats.MyTrips,
                MyActiveTrips = stats.MyActiveTrips,
                MyPendingRequests = stats.MyPendingRequests,
                MyApprovedRequests = stats.MyApprovedRequests,
                MySubscriptions = stats.MySubscriptions,
                TotalTracks = stats.TotalTracks,
                TotalTrackDistanceKm = stats.TotalTrackDistanceKm,
                TripRequestsTotal = stats.TripRequestsTotal,
                TripRequestsPending = stats.TripRequestsPending,
                TripRequestsApproved = stats.TripRequestsApproved,
                SubscriptionsTotal = stats.SubscriptionsTotal,
                SubscriptionsActive = stats.SubscriptionsActive,

                TripRequestStatus = new List<DashboardChartPoint>
                {
                    new() { Label = "Approved", I18nKey = "dashboard_request_approved", Value = stats.TripRequestsApproved },
                    new() { Label = "Pending", I18nKey = "dashboard_request_pending", Value = stats.TripRequestsPending }
                },

                RecentTrips = stats.RecentTrips.Select(t => new DashboardRecentTrip
                {
                    Id = t.Id,
                    TripType = t.TripType,
                    DateTime = t.DateTime,
                    Status = t.Status,
                    RangeRiders = t.RangeRiders,
                    Cost = t.Cost,
                    TrackRoute = t.TrackRoute
                }).ToList(),

                RecentTripRequests = stats.RecentTripRequests.Select(r => new DashboardRecentRequest
                {
                    Id = r.Id,
                    Status = r.Status,
                    TripType = r.TripType,
                    AdminName = r.AdminName
                }).ToList()
            };
        }

        private async Task<DashboardViewModel> BuildPaymentPointDashboardAsync()
        {
            var appUserId = _tokenHelper.GetUserId();
            var stats = await _client.PaymentPointAsync(appUserId);
            if (stats == null)
                return new DashboardViewModel { Scope = DashboardScope.PaymentPoint };

            var pendingTotal = stats.ShopPackagesTotal + stats.RiderPackagesTotal + stats.SubscriptionsTotal;

            return new DashboardViewModel
            {
                Scope = DashboardScope.PaymentPoint,
                TitleI18nKey = "dashboard_pp_title",
                SubtitleI18nKey = "dashboard_pp_subtitle",
                PointName = stats.PointName,
                PendingShopPackages = stats.PendingShopPackages,
                PendingRiderPackages = stats.PendingRiderPackages,
                PendingSubscriptionTrips = stats.PendingSubscriptionTrips,
                MyWalletBalance = stats.MyWalletBalance,
                MyCommissionEarned = stats.MyCommissionEarned,
                MyPointIsActive = stats.MyPointIsActive,

                UsersByRole = new List<DashboardChartPoint>
                {
                    new() { Label = "Shop Packages", I18nKey = "dashboard_pp_pending_shop", Value = stats.ShopPackagesTotal },
                    new() { Label = "Rider Packages", I18nKey = "dashboard_pp_pending_rider", Value = stats.RiderPackagesTotal },
                    new() { Label = "Subscriptions", I18nKey = "dashboard_pp_pending_subscriptions", Value = stats.SubscriptionsTotal }
                },

                TripRequestStatus = new List<DashboardChartPoint>
                {
                    new() { Label = "Shop", I18nKey = "dashboard_pp_type_shop", Value = stats.ShopPackagesTotal },
                    new() { Label = "Rider", I18nKey = "dashboard_pp_type_rider", Value = stats.RiderPackagesTotal },
                    new() { Label = "Trip", I18nKey = "dashboard_pp_type_subscription", Value = stats.SubscriptionsTotal }
                },

                RecentPendingPayments = stats.RecentPendingPayments.Select(p => new DashboardRecentPayment
                {
                    Id = p.Id,
                    Title = p.Title,
                    Subtitle = p.Subtitle,
                    Amount = p.Amount,
                    TypeI18nKey = p.TypeI18nKey,
                    DetailsUrl = p.DetailsUrl
                }).ToList(),

                RiderPackagesTotal = stats.RiderPackagesTotal,
                ShopPackagesTotal = stats.ShopPackagesTotal,
                SubscriptionsTotal = stats.SubscriptionsTotal,
                SubscriptionsActive = pendingTotal
            };
        }

        private async Task<DashboardViewModel> BuildCompanyDashboardAsync()
        {
            var appUserId = _tokenHelper.GetUserId();
            var stats = await _client.CompanyGETAsync(appUserId);
            if (stats == null)
                return new DashboardViewModel { Scope = DashboardScope.Company };

            return new DashboardViewModel
            {
                Scope = DashboardScope.Company,
                TitleI18nKey = "dashboard_company_title",
                SubtitleI18nKey = "dashboard_company_subtitle",
                CompanyName = stats.CompanyName,
                MyTrips = stats.MyTrips,
                MyFreeTrips = stats.MyFreeTrips,
                MyActiveTrips = stats.MyActiveTrips,
                MyPendingRequests = stats.MyPendingRequests,
                MyApprovedRequests = stats.MyApprovedRequests,
                TripRequestsTotal = stats.TripRequestsTotal,
                TripRequestsPending = stats.TripRequestsPending,
                TripRequestsApproved = stats.TripRequestsApproved,
                AvgTripCost = stats.AvgTripCost,

                TripRequestStatus = new List<DashboardChartPoint>
                {
                    new() { Label = "Approved", I18nKey = "dashboard_request_approved", Value = stats.TripRequestsApproved },
                    new() { Label = "Pending", I18nKey = "dashboard_request_pending", Value = stats.TripRequestsPending }
                },

                RecentTrips = stats.RecentTrips.Select(t => new DashboardRecentTrip
                {
                    Id = t.Id,
                    TripType = t.TripType,
                    DateTime = t.DateTime,
                    Status = t.Status,
                    RangeRiders = t.RangeRiders,
                    Cost = t.Cost,
                    TrackRoute = t.TrackRoute
                }).ToList(),

                RecentTripRequests = stats.RecentTripRequests.Select(r => new DashboardRecentRequest
                {
                    Id = r.Id,
                    Status = r.Status,
                    TripType = r.TripType,
                    AdminName = r.AdminName
                }).ToList()
            };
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
