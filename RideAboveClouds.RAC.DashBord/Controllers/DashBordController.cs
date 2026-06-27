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

        private async Task<int?> GetCurrentDomainUserIdAsync()
        {
            var appUserId = _tokenHelper.GetUserId();
            if (string.IsNullOrEmpty(appUserId))
                return null;

            var user = await SafeFetch(() => _client.GetByApplicationUserIdAsync(appUserId));
            return user?.Id;
        }

        private async Task<DashboardViewModel> BuildAdminDashboardAsync()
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

            var monthKeys = BuildMonthKeys();

            return new DashboardViewModel
            {
                Scope = DashboardScope.Admin,
                TitleI18nKey = "dashboard_title",
                SubtitleI18nKey = "dashboard_subtitle",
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

        private async Task<DashboardViewModel> BuildSupervisorDashboardAsync()
        {
            var domainUserId = await GetCurrentDomainUserIdAsync();
            var monthKeys = BuildMonthKeys();

            var tripsTask = SafeFetch(() => _client.TripAllAsync());
            var tripRequestsTask = SafeFetch(() => _client.TripRequestAllAsync());
            var tracksTask = SafeFetch(() => _client.TrackAllAsync());
            var subscriptionsTask = SafeFetch(() => _client.SubscriptionTripAllAsync());

            await Task.WhenAll(tripsTask, tripRequestsTask, tracksTask, subscriptionsTask);

            var allTrips = (await tripsTask ?? new List<TripDto>()).ToList();
            var allRequests = (await tripRequestsTask ?? new List<TripRequestDto>()).ToList();
            var tracks = await tracksTask ?? new List<TrackDto>();
            var allSubscriptions = (await subscriptionsTask ?? new List<SubscriptionTripDto>()).ToList();

            var myTrips = domainUserId.HasValue
                ? allTrips.Where(t => t.OrginatorId == domainUserId.Value).ToList()
                : new List<TripDto>();

            var myTripIds = myTrips.Select(t => t.Id).ToHashSet();
            var myRequests = allRequests.Where(r => r.Trip != null && myTripIds.Contains(r.TripId)).ToList();
            var mySubscriptions = allSubscriptions.Where(s => s.Trip != null && myTripIds.Contains(s.TripId)).ToList();

            return new DashboardViewModel
            {
                Scope = DashboardScope.Supervisor,
                TitleI18nKey = "dashboard_supervisor_title",
                SubtitleI18nKey = "dashboard_supervisor_subtitle",
                MyTrips = myTrips.Count,
                MyActiveTrips = myTrips.Count(t => t.Status),
                MyPendingRequests = myRequests.Count(r => !r.Status),
                MyApprovedRequests = myRequests.Count(r => r.Status),
                MySubscriptions = mySubscriptions.Count(s => s.Status),
                TotalTracks = tracks.Count,
                TotalTrackDistanceKm = tracks.Sum(t => t.TotalDistance),
                TripRequestsTotal = myRequests.Count,
                TripRequestsPending = myRequests.Count(r => !r.Status),
                TripRequestsApproved = myRequests.Count(r => r.Status),
                SubscriptionsTotal = mySubscriptions.Count,
                SubscriptionsActive = mySubscriptions.Count(s => s.Status),

                TripsByMonth = monthKeys.Select(m => new DashboardChartPoint
                {
                    Label = m.ToString("MMM yyyy"),
                    Value = myTrips.Count(t => t.DateTime.Year == m.Year && t.DateTime.Month == m.Month)
                }).ToList(),

                TripsByType = myTrips
                    .GroupBy(t => string.IsNullOrWhiteSpace(t.TripType) ? "Unknown" : t.TripType)
                    .OrderByDescending(g => g.Count())
                    .Select(g => new DashboardChartPoint { Label = g.Key, Value = g.Count() })
                    .ToList(),

                TripRequestStatus = new List<DashboardChartPoint>
                {
                    new() { Label = "Approved", I18nKey = "dashboard_request_approved", Value = myRequests.Count(r => r.Status) },
                    new() { Label = "Pending", I18nKey = "dashboard_request_pending", Value = myRequests.Count(r => !r.Status) }
                },

                SubscriptionsByMonth = monthKeys.Select(m => new DashboardChartPoint
                {
                    Label = m.ToString("MMM yyyy"),
                    Value = mySubscriptions.Count(s =>
                        s.CreatedDate.HasValue &&
                        s.CreatedDate.Value.Year == m.Year &&
                        s.CreatedDate.Value.Month == m.Month)
                }).ToList(),

                RecentTrips = myTrips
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

                RecentTripRequests = myRequests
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

        private async Task<DashboardViewModel> BuildPaymentPointDashboardAsync()
        {
            var domainUserId = await GetCurrentDomainUserIdAsync();

            var pointTask = domainUserId.HasValue
                ? SafeFetch(() => _client.GetPaymentPointByUserIdAsync(domainUserId.Value))
                : Task.FromResult<PaymentPointDto?>(null);
            var shopPackagesTask = SafeFetch(() => _client.GetAllShopePackageAsync());
            var riderPackagesTask = SafeFetch(() => _client.GetAllRiderPackageAsync());
            var subscriptionsTask = SafeFetch(() => _client.GetAllSubscriptionsTripAsync());

            await Task.WhenAll(pointTask, shopPackagesTask, riderPackagesTask, subscriptionsTask);

            var point = await pointTask;
            var shopPackages = (await shopPackagesTask ?? new List<ShopePackageDto>()).ToList();
            var riderPackages = (await riderPackagesTask ?? new List<RiderPackageDto>()).ToList();
            var subscriptions = (await subscriptionsTask ?? new List<SubscriptionTripDto>()).ToList();

            var pendingTotal = shopPackages.Count + riderPackages.Count + subscriptions.Count;

            var recentPayments = shopPackages
                .Take(3)
                .Select(p => new DashboardRecentPayment
                {
                    Id = p.Id,
                    Title = p.Shope?.Name ?? $"#{p.Id}",
                    Subtitle = p.ShopePachagePlan?.Name ?? "—",
                    Amount = p.Price,
                    TypeI18nKey = "dashboard_pp_type_shop",
                    DetailsUrl = $"/PaymentsShopePackage/ShowDetails/{p.Id}"
                })
                .Concat(riderPackages.Take(3).Select(p => new DashboardRecentPayment
                {
                    Id = p.Id,
                    Title = p.Rider?.DisplayName ?? p.Rider?.UserName ?? $"#{p.Id}",
                    Subtitle = p.RiderPackagePlan?.Name ?? "—",
                    Amount = p.Price,
                    TypeI18nKey = "dashboard_pp_type_rider",
                    DetailsUrl = $"/PaymentsRiderPackage/ShowDetails/{p.Id}"
                }))
                .Concat(subscriptions.Take(3).Select(s => new DashboardRecentPayment
                {
                    Id = s.Id,
                    Title = s.Subscriber?.DisplayName ?? s.Subscriber?.UserName ?? $"#{s.Id}",
                    Subtitle = s.Trip?.TripType ?? "—",
                    Amount = s.Trip?.Cost ?? 0,
                    TypeI18nKey = "dashboard_pp_type_subscription",
                    DetailsUrl = $"/PaymentsSubscriptionTrip/ShowDetails/{s.Id}"
                }))
                .Take(8)
                .ToList();

            return new DashboardViewModel
            {
                Scope = DashboardScope.PaymentPoint,
                TitleI18nKey = "dashboard_pp_title",
                SubtitleI18nKey = "dashboard_pp_subtitle",
                PointName = point?.ChashPointName,
                PendingShopPackages = shopPackages.Count,
                PendingRiderPackages = riderPackages.Count,
                PendingSubscriptionTrips = subscriptions.Count,
                MyWalletBalance = point?.WalletBalance ?? 0,
                MyCommissionEarned = point?.TotalCommissionEarned ?? 0,
                MyPointIsActive = point?.IsActivePoint ?? false,

                UsersByRole = new List<DashboardChartPoint>
                {
                    new() { Label = "Shop Packages", I18nKey = "dashboard_pp_pending_shop", Value = shopPackages.Count },
                    new() { Label = "Rider Packages", I18nKey = "dashboard_pp_pending_rider", Value = riderPackages.Count },
                    new() { Label = "Subscriptions", I18nKey = "dashboard_pp_pending_subscriptions", Value = subscriptions.Count }
                },

                TripRequestStatus = new List<DashboardChartPoint>
                {
                    new() { Label = "Shop", I18nKey = "dashboard_pp_type_shop", Value = shopPackages.Count },
                    new() { Label = "Rider", I18nKey = "dashboard_pp_type_rider", Value = riderPackages.Count },
                    new() { Label = "Trip", I18nKey = "dashboard_pp_type_subscription", Value = subscriptions.Count }
                },

                TripsByMonth = BuildMonthKeys().Select(m => new DashboardChartPoint
                {
                    Label = m.ToString("MMM yyyy"),
                    Value = shopPackages.Count(p => p.CreatedDate?.Year == m.Year && p.CreatedDate?.Month == m.Month)
                          + riderPackages.Count(p => p.CreatedDate?.Year == m.Year && p.CreatedDate?.Month == m.Month)
                          + subscriptions.Count(s => s.CreatedDate?.Year == m.Year && s.CreatedDate?.Month == m.Month)
                }).ToList(),

                RecentPendingPayments = recentPayments,
                RiderPackagesTotal = riderPackages.Count,
                ShopPackagesTotal = shopPackages.Count,
                SubscriptionsTotal = subscriptions.Count,
                SubscriptionsActive = pendingTotal
            };
        }

        private async Task<DashboardViewModel> BuildCompanyDashboardAsync()
        {
            var domainUserId = await GetCurrentDomainUserIdAsync();
            var monthKeys = BuildMonthKeys();

            var companyTask = domainUserId.HasValue
                ? SafeFetch(() => _client.GetCompanyByUserIdAsync(domainUserId.Value))
                : Task.FromResult<SponsoringCompanyDto?>(null);
            var tripsTask = SafeFetch(() => _client.TripAllAsync());
            var tripRequestsTask = SafeFetch(() => _client.TripRequestAllAsync());

            await Task.WhenAll(companyTask, tripsTask, tripRequestsTask);

            var company = await companyTask;
            var allTrips = (await tripsTask ?? new List<TripDto>()).ToList();
            var allRequests = (await tripRequestsTask ?? new List<TripRequestDto>()).ToList();

            var myTrips = domainUserId.HasValue
                ? allTrips.Where(t => t.OrginatorId == domainUserId.Value).ToList()
                : new List<TripDto>();

            var myTripIds = myTrips.Select(t => t.Id).ToHashSet();
            var myRequests = allRequests.Where(r => r.Trip != null && myTripIds.Contains(r.TripId)).ToList();
            var freeTrips = myTrips.Where(t =>
                string.Equals(t.TripType, "Free", StringComparison.OrdinalIgnoreCase)).ToList();

            return new DashboardViewModel
            {
                Scope = DashboardScope.Company,
                TitleI18nKey = "dashboard_company_title",
                SubtitleI18nKey = "dashboard_company_subtitle",
                CompanyName = company?.CompanyName,
                MyTrips = myTrips.Count,
                MyFreeTrips = freeTrips.Count,
                MyActiveTrips = myTrips.Count(t => t.Status),
                MyPendingRequests = myRequests.Count(r => !r.Status),
                MyApprovedRequests = myRequests.Count(r => r.Status),
                TripRequestsTotal = myRequests.Count,
                TripRequestsPending = myRequests.Count(r => !r.Status),
                TripRequestsApproved = myRequests.Count(r => r.Status),
                AvgTripCost = 0,

                TripsByMonth = monthKeys.Select(m => new DashboardChartPoint
                {
                    Label = m.ToString("MMM yyyy"),
                    Value = myTrips.Count(t => t.DateTime.Year == m.Year && t.DateTime.Month == m.Month)
                }).ToList(),

                TripRequestStatus = new List<DashboardChartPoint>
                {
                    new() { Label = "Approved", I18nKey = "dashboard_request_approved", Value = myRequests.Count(r => r.Status) },
                    new() { Label = "Pending", I18nKey = "dashboard_request_pending", Value = myRequests.Count(r => !r.Status) }
                },

                TripsByType = new List<DashboardChartPoint>
                {
                    new() { Label = "Active", I18nKey = "common_active", Value = myTrips.Count(t => t.Status) },
                    new() { Label = "Inactive", I18nKey = "common_inactive", Value = myTrips.Count(t => !t.Status) }
                },

                RecentTrips = myTrips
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

                RecentTripRequests = myRequests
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

        private static List<DateTimeOffset> BuildMonthKeys()
        {
            var now = DateTimeOffset.UtcNow;
            return Enumerable.Range(0, 6)
                .Select(i => now.AddMonths(-5 + i))
                .ToList();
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
