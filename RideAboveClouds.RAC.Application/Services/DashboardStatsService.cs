using RideAboveClouds.RAC.Application.Contracts.Implementations;
using RideAboveClouds.RAC.Application.Contracts.Identity;
using RideAboveClouds.RAC.Application.Contracts.Persistence;
using RideAboveClouds.RAC.Application.DTOs.DashboardDtos;

namespace RideAboveClouds.RAC.Application.Services
{
    public class DashboardStatsService : IDashboardStatsService
    {
        private readonly IUserServiceIdentity _userServiceIdentity;
        private readonly ITripRepository _tripRepository;
        private readonly ITrackRepository _trackRepository;
        private readonly IPaymentPointRepository _paymentPointRepository;
        private readonly IGovernorateRepository _governorateRepository;
        private readonly IAreaRepository _areaRepository;
        private readonly IShopeRepository _shopeRepository;
        private readonly ITripRequestRepository _tripRequestRepository;
        private readonly ISubscriptionTripRepository _subscriptionTripRepository;
        private readonly IRiderPackageRepository _riderPackageRepository;
        private readonly IShopePackageRepository _shopePackageRepository;
        private readonly IProccesPaymentRepository _proccesPaymentRepository;
        private readonly ISponsoringCompanyRepository _sponsoringCompanyRepository;

        public DashboardStatsService(IUserServiceIdentity userServiceIdentity, ITripRepository tripRepository,
            ITrackRepository trackRepository, IPaymentPointRepository paymentPointRepository,
            IGovernorateRepository governorateRepository, IAreaRepository areaRepository,
            IShopeRepository shopeRepository, ITripRequestRepository tripRequestRepository,
            ISubscriptionTripRepository subscriptionTripRepository, IRiderPackageRepository riderPackageRepository,
            IShopePackageRepository shopePackageRepository, IProccesPaymentRepository proccesPaymentRepository,
            ISponsoringCompanyRepository sponsoringCompanyRepository)
        {
            _userServiceIdentity = userServiceIdentity;
            _tripRepository = tripRepository;
            _trackRepository = trackRepository;
            _paymentPointRepository = paymentPointRepository;
            _governorateRepository = governorateRepository;
            _areaRepository = areaRepository;
            _shopeRepository = shopeRepository;
            _tripRequestRepository = tripRequestRepository;
            _subscriptionTripRepository = subscriptionTripRepository;
            _riderPackageRepository = riderPackageRepository;
            _shopePackageRepository = shopePackageRepository;
            _proccesPaymentRepository = proccesPaymentRepository;
            _sponsoringCompanyRepository = sponsoringCompanyRepository;
        }

        public async Task<AdminDashboardStatsDto> GetAdminStatsAsync()
        {
            var ridersCount = await _userServiceIdentity.GetUserCountByRoleAsync("Rider");
            var supervisorsCount = await _userServiceIdentity.GetUserCountByRoleAsync("Supervisor");
            var adminsCount = await _userServiceIdentity.GetUserCountByRoleAsync("Administrator");
            var companiesCount = await _userServiceIdentity.GetUserCountByRoleAsync("Company");
            var paymentPointUsersCount = await _userServiceIdentity.GetUserCountByRoleAsync("PaymentPoint");


            var paymentPoints = (await _paymentPointRepository.GetAllAsync()).ToList();
            var trips = (await _tripRepository.GetAllAsync()).ToList();
            var tracks = (await _trackRepository.GetAllAsync()).ToList();
            var shops = (await _shopeRepository.GetAllAsync()).ToList();
            var governorates = (await _governorateRepository.GetAllAsync()).ToList();
            var areas = (await _areaRepository.GetAllAsync()).ToList();
            var tripRequests = (await _tripRequestRepository.GetAllAsync()).ToList();
            var subscriptions = (await _subscriptionTripRepository.GetAllAsync()).ToList();
            var riderPackages = (await _riderPackageRepository.GetAllAsync()).ToList();
            var shopPackages = (await _shopePackageRepository.GetAllAsync()).ToList();
            var payments = (await _proccesPaymentRepository.GetAllAsync()).ToList();


            var recentTrips = trips
                .OrderByDescending(t => t.DateTime)
                .Take(5)
                .Select(t => new DashboardRecentTripDto
                {
                    Id = t.Id,
                    TripType = t.TripType.ToString(),
                    DateTime = t.DateTime,
                    Status = t.Status,
                    RangeRiders = t.RangeRiders,
                    Cost = t.Cost,
                    TrackRoute = "—"
                })
                .ToList();


            var recentRequests = tripRequests
                .OrderByDescending(r => r.Id)
                .Take(5)
                .Select(r => new DashboardRecentRequestDto
                {
                    Id = r.Id,
                    Status = r.Status,
                    TripType = "—",
                    AdminName = "—"
                })
                .ToList();


            return new AdminDashboardStatsDto
            {
                TotalRiders = ridersCount,
                TotalSupervisors = supervisorsCount,
                TotalAdmins = adminsCount,
                TotalCompanies = companiesCount,
                TotalPaymentPointUsers = paymentPointUsersCount,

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

                TotalPaymentsRevenue = payments
                    .Where(p => p.Status)
                    .Sum(p => p.PaidValue),

                TotalWalletBalance = paymentPoints.Sum(p => p.WalletBalance),

                AvgTripCost = trips.Count > 0
                    ? trips.Average(t => t.Cost)
                    : 0,

                RecentTrips = recentTrips,
                RecentTripRequests = recentRequests
            };
        }

        public async Task<SupervisorDashboardStatsDto> GetSupervisorStatsAsync(int domainUserId)
        {
            var allTrips = (await _tripRepository.GetAllAsync())
                .Where(t => t.OrginatorId == domainUserId)
                .ToList();

            var allRequests = (await _tripRequestRepository.GetAllAsync())
                .ToList();

            var tracks = (await _trackRepository.GetAllAsync())
                .ToList();

            var allSubscriptions = (await _subscriptionTripRepository.GetAllAsync())
                .ToList();


            var myTripIds = allTrips
                .Select(t => t.Id)
                .ToHashSet();


            var myRequests = allRequests
                .Where(r => myTripIds.Contains(r.TripId))
                .ToList();


            var mySubscriptions = allSubscriptions
                .Where(s => myTripIds.Contains(s.TripId))
                .ToList();


            var recentTrips = allTrips
                .OrderByDescending(t => t.DateTime)
                .Take(5)
                .Select(t => new DashboardRecentTripDto
                {
                    Id = t.Id,
                    TripType = t.TripType.ToString(),
                    DateTime = t.DateTime,
                    Status = t.Status,
                    RangeRiders = t.RangeRiders,
                    Cost = t.Cost,
                    TrackRoute = "—"
                })
                .ToList();


            var recentRequests = myRequests
                .OrderByDescending(r => r.Id)
                .Take(5)
                .Select(r => new DashboardRecentRequestDto
                {
                    Id = r.Id,
                    Status = r.Status,
                    TripType = "—",
                    AdminName = "—"
                })
                .ToList();


            return new SupervisorDashboardStatsDto
            {
                MyTrips = allTrips.Count,

                MyActiveTrips = allTrips.Count(t => t.Status),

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


                RecentTrips = recentTrips,

                RecentTripRequests = recentRequests
            };
        }

        public async Task<PaymentPointDashboardStatsDto> GetPaymentPointStatsAsync(int domainUserId)
        {
            var point = await _paymentPointRepository
                .GetPaymentPointWithDetailsByUserIdAsync(domainUserId);

            var shopPackages = (await _shopePackageRepository.GetAllAsync()).ToList();

            var riderPackages = (await _riderPackageRepository.GetAllAsync()).ToList();

            var subscriptions = (await _subscriptionTripRepository.GetAllAsync()).ToList();


            var recentPayments = shopPackages
                .Take(3)
                .Select(p => new DashboardRecentPaymentDto
                {
                    Id = p.Id,
                    Title = $"Shop Package #{p.Id}",
                    Subtitle = "—",
                    Amount = p.Price,
                    TypeI18nKey = "dashboard_pp_type_shop",
                    DetailsUrl = $"/PaymentsShopePackage/ShowDetails/{p.Id}"
                })
                .Concat(
                    riderPackages.Take(3).Select(p => new DashboardRecentPaymentDto
                    {
                        Id = p.Id,
                        Title = $"Rider Package #{p.Id}",
                        Subtitle = "—",
                        Amount = p.Price,
                        TypeI18nKey = "dashboard_pp_type_rider",
                        DetailsUrl = $"/PaymentsRiderPackage/ShowDetails/{p.Id}"
                    })
                )
                .Concat(
                    subscriptions.Take(3).Select(s => new DashboardRecentPaymentDto
                    {
                        Id = s.Id,
                        Title = $"Subscription #{s.Id}",
                        Subtitle = "—",
                        Amount = s.Trip?.Cost ?? 0,
                        TypeI18nKey = "dashboard_pp_type_subscription",
                        DetailsUrl = $"/PaymentsSubscriptionTrip/ShowDetails/{s.Id}"
                    })
                )
                .Take(8)
                .ToList();


            return new PaymentPointDashboardStatsDto
            {
                PointName = point?.ChashPointName,

                PendingShopPackages = shopPackages.Count,

                PendingRiderPackages = riderPackages.Count,

                PendingSubscriptionTrips = subscriptions.Count,

                MyWalletBalance = point?.WalletBalance ?? 0,

                MyCommissionEarned = point?.TotalCommissionEarned ?? 0,

                MyPointIsActive = point?.IsActivePoint ?? false,

                RiderPackagesTotal = riderPackages.Count,

                ShopPackagesTotal = shopPackages.Count,

                SubscriptionsTotal = subscriptions.Count,

                SubscriptionsActive = subscriptions.Count(s => s.Status),

                RecentPendingPayments = recentPayments
            };
        }

        public async Task<CompanyDashboardStatsDto> GetCompanyStatsAsync(int domainUserId)
        {
            var company = await _sponsoringCompanyRepository
                .GetCompanyWithDetailsByUserIdAsync(domainUserId);


            var allTrips = (await _tripRepository.GetAllAsync())
                .ToList();


            var allRequests = (await _tripRequestRepository.GetAllAsync())
                .ToList();


            var myTrips = allTrips
                .Where(t => t.OrginatorId == domainUserId)
                .ToList();


            var myTripIds = myTrips
                .Select(t => t.Id)
                .ToHashSet();


            var myRequests = allRequests
                .Where(r => myTripIds.Contains(r.TripId))
                .ToList();


            var freeTrips = myTrips
                .Where(t => t.TripType == Domain.Enums.TripType.Free)
                .ToList();


            var recentTrips = myTrips
                .OrderByDescending(t => t.DateTime)
                .Take(5)
                .Select(t => new DashboardRecentTripDto
                {
                    Id = t.Id,
                    TripType = t.TripType.ToString(),
                    DateTime = t.DateTime,
                    Status = t.Status,
                    RangeRiders = t.RangeRiders,
                    Cost = t.Cost,
                    TrackRoute = "—"
                })
                .ToList();


            var recentRequests = myRequests
                .OrderByDescending(r => r.Id)
                .Take(5)
                .Select(r => new DashboardRecentRequestDto
                {
                    Id = r.Id,
                    Status = r.Status,
                    TripType = "—",
                    AdminName = "—"
                })
                .ToList();


            return new CompanyDashboardStatsDto
            {
                CompanyName = company?.CompanyName,

                MyTrips = myTrips.Count,

                MyFreeTrips = freeTrips.Count,

                MyActiveTrips = myTrips.Count(t => t.Status),


                MyPendingRequests = myRequests.Count(r => !r.Status),

                MyApprovedRequests = myRequests.Count(r => r.Status),


                TripRequestsTotal = myRequests.Count,

                TripRequestsPending = myRequests.Count(r => !r.Status),

                TripRequestsApproved = myRequests.Count(r => r.Status),


                AvgTripCost = myTrips.Count > 0
                    ? myTrips.Average(t => t.Cost)
                    : 0,


                RecentTrips = recentTrips,

                RecentTripRequests = recentRequests
            };
        }
    }
}
