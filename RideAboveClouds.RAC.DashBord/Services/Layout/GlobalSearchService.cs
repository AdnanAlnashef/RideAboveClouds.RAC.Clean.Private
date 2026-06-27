using RideAboveClouds.RAC.DashBord.Services.Base;
using RideAboveClouds.RAC.DashBord.ViewModels;

namespace RideAboveClouds.RAC.DashBord.Services.Layout
{
    public class GlobalSearchService : IGlobalSearchService
    {
        private const int MaxResults = 20;
        private readonly IClient _client;

        public GlobalSearchService(IClient client)
        {
            _client = client;
        }

        public async Task<IReadOnlyList<GlobalSearchItemViewModel>> SearchAsync(string query, string role)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Trim().Length < 2)
                return Array.Empty<GlobalSearchItemViewModel>();

            var q = query.Trim().ToLowerInvariant();
            var results = new List<GlobalSearchItemViewModel>();

            if (CanSearchTrips(role))
                await SearchTripsAsync(q, results);

            if (CanSearchTracks(role))
                await SearchTracksAsync(q, results);

            if (CanSearchUsers(role))
                await SearchUsersAsync(q, results);

            if (CanSearchPaymentPoints(role))
                await SearchPaymentPointsAsync(q, results);

            if (CanSearchTripRequests(role))
                await SearchTripRequestsAsync(q, results);

            if (CanSearchShops(role))
                await SearchShopsAsync(q, results);

            if (CanSearchGovernorates(role))
                await SearchGovernoratesAsync(q, results);

            if (CanSearchAreas(role))
                await SearchAreasAsync(q, results);

            if (CanSearchPayments(role))
            {
                await SearchRiderPackagesAsync(q, results);
                await SearchShopPackagesAsync(q, results);
                await SearchSubscriptionTripsAsync(q, results);
            }

            return results.Take(MaxResults).ToList();
        }

        private static bool CanSearchTrips(string role) =>
            role is "SuperAdmin" or "Administrator" or "Supervisor";

        private static bool CanSearchTracks(string role) =>
            role is "SuperAdmin" or "Administrator" or "Supervisor";

        private static bool CanSearchUsers(string role) =>
            role is "SuperAdmin" or "Administrator";

        private static bool CanSearchPaymentPoints(string role) =>
            role is "SuperAdmin" or "Administrator";

        private static bool CanSearchTripRequests(string role) =>
            role is "SuperAdmin" or "Administrator" or "Supervisor";

        private static bool CanSearchShops(string role) =>
            role is "SuperAdmin" or "Administrator";

        private static bool CanSearchGovernorates(string role) =>
            role is "SuperAdmin" or "Administrator";

        private static bool CanSearchAreas(string role) =>
            role is "SuperAdmin" or "Administrator";

        private static bool CanSearchPayments(string role) =>
            role is "PaymentPoint";

        private async Task SearchTripsAsync(string q, List<GlobalSearchItemViewModel> results)
        {
            var trips = await SafeFetch(() => _client.TripAllAsync());
            foreach (var trip in trips.Where(t => MatchesTrip(t, q)).Take(5))
            {
                results.Add(new GlobalSearchItemViewModel
                {
                    Title = trip.TripType ?? $"Trip #{trip.Id}",
                    Subtitle = $"{trip.DateTime:yyyy-MM-dd} · {trip.Cost:N1}",
                    CategoryI18nKey = "layout_search_cat_trips",
                    Url = $"/Trip/EditTrip/{trip.Id}",
                    Type = "trip"
                });
            }
        }

        private async Task SearchTracksAsync(string q, List<GlobalSearchItemViewModel> results)
        {
            var tracks = await SafeFetch(() => _client.TrackAllAsync());
            foreach (var track in tracks.Where(t => MatchesTrack(t, q)).Take(5))
            {
                var route = $"{track.StartingPoint?.Name ?? "—"} → {track.EndingPoint?.Name ?? "—"}";
                results.Add(new GlobalSearchItemViewModel
                {
                    Title = route,
                    Subtitle = $"{track.TotalDistance:N1} km · {track.ExpectedTime:N0} min",
                    CategoryI18nKey = "layout_search_cat_tracks",
                    Url = $"/Track/ViewMap/{track.Id}",
                    Type = "track"
                });
            }
        }

        private async Task SearchUsersAsync(string q, List<GlobalSearchItemViewModel> results)
        {
            foreach (var role in new[] { "Rider", "Supervisor", "Administrator", "PaymentPoint", "Company" })
            {
                var users = await SafeFetch(() => _client.UserAllAsync(role));
                foreach (var user in users.Where(u => MatchesUser(u, q)).Take(3))
                {
                    results.Add(new GlobalSearchItemViewModel
                    {
                        Title = ResolveUserName(user),
                        Subtitle = $"{role} · {user.Email}",
                        CategoryI18nKey = "layout_search_cat_users",
                        Url = "/User/Index",
                        Type = "user"
                    });
                }
            }
        }

        private async Task SearchPaymentPointsAsync(string q, List<GlobalSearchItemViewModel> results)
        {
            var points = await SafeFetch(() => _client.PaymentPointAllAsync());
            foreach (var point in points.Where(p => MatchesPaymentPoint(p, q)).Take(5))
            {
                results.Add(new GlobalSearchItemViewModel
                {
                    Title = point.ChashPointName ?? $"Point #{point.Id}",
                    Subtitle = point.User?.Email ?? point.Address ?? "",
                    CategoryI18nKey = "layout_search_cat_payment_points",
                    Url = $"/PaymentPoint/ShowDetails/{point.Id}",
                    Type = "payment-point"
                });
            }
        }

        private async Task SearchTripRequestsAsync(string q, List<GlobalSearchItemViewModel> results)
        {
            var requests = await SafeFetch(() => _client.TripRequestAllAsync());
            foreach (var req in requests.Where(r => MatchesTripRequest(r, q)).Take(5))
            {
                results.Add(new GlobalSearchItemViewModel
                {
                    Title = $"Request #{req.Id}",
                    Subtitle = req.Trip?.TripType ?? "",
                    CategoryI18nKey = "layout_search_cat_trip_requests",
                    Url = $"/TripRequest/ShowDetails/{req.Id}",
                    Type = "trip-request"
                });
            }
        }

        private async Task SearchShopsAsync(string q, List<GlobalSearchItemViewModel> results)
        {
            var shops = await SafeFetch(() => _client.ShopeAllAsync());
            foreach (var shop in shops.Where(s => MatchesShop(s, q)).Take(5))
            {
                results.Add(new GlobalSearchItemViewModel
                {
                    Title = shop.Name ?? $"Shop #{shop.Id}",
                    Subtitle = shop.Code.ToString(),
                    CategoryI18nKey = "layout_search_cat_shops",
                    Url = $"/ShopeSuperAdmin/ShowDetails/{shop.Id}",
                    Type = "shop"
                });
            }
        }

        private async Task SearchGovernoratesAsync(string q, List<GlobalSearchItemViewModel> results)
        {
            var items = await SafeFetch(() => _client.GovernorateAllAsync());
            foreach (var gov in items.Where(g => Contains(g.Name, q)).Take(3))
            {
                results.Add(new GlobalSearchItemViewModel
                {
                    Title = gov.Name ?? $"#{gov.Id}",
                    Subtitle = $"ID: {gov.Id}",
                    CategoryI18nKey = "layout_search_cat_governorates",
                    Url = "/Governorate/Index",
                    Type = "governorate"
                });
            }
        }

        private async Task SearchAreasAsync(string q, List<GlobalSearchItemViewModel> results)
        {
            var items = await SafeFetch(() => _client.AreaAllAsync());
            foreach (var area in items.Where(a => Contains(a.Name, q)).Take(3))
            {
                results.Add(new GlobalSearchItemViewModel
                {
                    Title = area.Name ?? $"#{area.Id}",
                    Subtitle = area.Governorate?.Name ?? "",
                    CategoryI18nKey = "layout_search_cat_areas",
                    Url = $"/Area/Index?governorateId={area.GovernorateId}",
                    Type = "area"
                });
            }
        }

        private async Task SearchRiderPackagesAsync(string q, List<GlobalSearchItemViewModel> results)
        {
            var items = await SafeFetch(() => _client.RiderPackageAllAsync());
            foreach (var pkg in items.Where(p => MatchesRiderPackage(p, q)).Take(4))
            {
                results.Add(new GlobalSearchItemViewModel
                {
                    Title = pkg.Rider?.DisplayName ?? $"Package #{pkg.Id}",
                    Subtitle = $"{pkg.Price:N1} · {pkg.DurationInDays} days",
                    CategoryI18nKey = "layout_search_cat_rider_packages",
                    Url = $"/PaymentsRiderPackage/ShowDetails/{pkg.Id}",
                    Type = "rider-package"
                });
            }
        }

        private async Task SearchShopPackagesAsync(string q, List<GlobalSearchItemViewModel> results)
        {
            var items = await SafeFetch(() => _client.ShopePackageAllAsync());
            foreach (var pkg in items.Where(p => MatchesShopPackage(p, q)).Take(4))
            {
                results.Add(new GlobalSearchItemViewModel
                {
                    Title = pkg.Shope?.Name ?? $"Package #{pkg.Id}",
                    Subtitle = $"{pkg.Price:N1}",
                    CategoryI18nKey = "layout_search_cat_shop_packages",
                    Url = $"/PaymentsShopePackage/ShowDetails/{pkg.Id}",
                    Type = "shop-package"
                });
            }
        }

        private async Task SearchSubscriptionTripsAsync(string q, List<GlobalSearchItemViewModel> results)
        {
            var items = await SafeFetch(() => _client.SubscriptionTripAllAsync());
            foreach (var sub in items.Where(s => MatchesSubscription(s, q)).Take(4))
            {
                results.Add(new GlobalSearchItemViewModel
                {
                    Title = sub.Subscriber?.DisplayName ?? $"Subscription #{sub.Id}",
                    Subtitle = sub.Trip?.TripType ?? "",
                    CategoryI18nKey = "layout_search_cat_subscriptions",
                    Url = $"/PaymentsSubscriptionTrip/ShowDetails/{sub.Id}",
                    Type = "subscription"
                });
            }
        }

        private static bool MatchesTrip(TripDto t, string q) =>
            Contains(t.TripType, q) ||
            Contains(t.Id.ToString(), q) ||
            Contains(t.ConfirmationCode.ToString(), q) ||
            Contains(t.User?.DisplayName, q) ||
            Contains(t.User?.Email, q);

        private static bool MatchesTrack(TrackDto t, string q) =>
            Contains(t.StartingPoint?.Name, q) ||
            Contains(t.EndingPoint?.Name, q) ||
            Contains(t.Id.ToString(), q);

        private static bool MatchesUser(UserDto u, string q) =>
            Contains(u.DisplayName, q) ||
            Contains(u.FirstName, q) ||
            Contains(u.LastName, q) ||
            Contains(u.Email, q) ||
            Contains(u.UserName, q) ||
            Contains(u.NationalId, q) ||
            Contains(u.PhoneNumber, q);

        private static bool MatchesPaymentPoint(PaymentPointDto p, string q) =>
            Contains(p.ChashPointName, q) ||
            Contains(p.Address, q) ||
            Contains(p.User?.DisplayName, q) ||
            Contains(p.User?.Email, q);

        private static bool MatchesTripRequest(TripRequestDto r, string q) =>
            Contains(r.Id.ToString(), q) ||
            Contains(r.Trip?.TripType, q) ||
            Contains(r.Admin?.DisplayName, q);

        private static bool MatchesShop(ShopeDto s, string q) =>
            Contains(s.Name, q) ||
            Contains(s.Code.ToString(), q);

        private static bool MatchesRiderPackage(RiderPackageDto p, string q) =>
            Contains(p.Rider?.DisplayName, q) ||
            Contains(p.Id.ToString(), q) ||
            Contains(p.RiderPackagePlan?.Name, q);

        private static bool MatchesShopPackage(ShopePackageDto p, string q) =>
            Contains(p.Shope?.Name, q) ||
            Contains(p.Id.ToString(), q);

        private static bool MatchesSubscription(SubscriptionTripDto s, string q) =>
            Contains(s.Subscriber?.DisplayName, q) ||
            Contains(s.Trip?.TripType, q) ||
            Contains(s.Id.ToString(), q);

        private static bool Contains(string? value, string q) =>
            !string.IsNullOrEmpty(value) && value.ToLowerInvariant().Contains(q);

        private static string ResolveUserName(UserDto user)
        {
            if (!string.IsNullOrWhiteSpace(user.DisplayName))
                return user.DisplayName;
            var full = $"{user.FirstName} {user.LastName}".Trim();
            return !string.IsNullOrWhiteSpace(full) ? full : user.UserName ?? user.Email ?? "User";
        }

        private static async Task<ICollection<T>> SafeFetch<T>(Func<Task<ICollection<T>>> fetch)
        {
            try
            {
                return await fetch();
            }
            catch
            {
                return Array.Empty<T>();
            }
        }
    }
}
