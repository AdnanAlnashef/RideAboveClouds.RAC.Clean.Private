namespace RideAboveClouds.RAC.DashBord.ViewModels
{
    public enum DashboardScope
    {
        Admin,
        Supervisor,
        PaymentPoint,
        Company
    }

    public class DashboardViewModel
    {
        public DashboardScope Scope { get; set; } = DashboardScope.Admin;
        public string TitleI18nKey { get; set; } = "dashboard_title";
        public string SubtitleI18nKey { get; set; } = "dashboard_subtitle";

        public int TotalUsers { get; set; }
        public int TotalRiders { get; set; }
        public int TotalSupervisors { get; set; }
        public int TotalAdmins { get; set; }
        public int TotalCompanies { get; set; }
        public int TotalPaymentPoints { get; set; }
        public int ActivePaymentPoints { get; set; }
        public int TotalTrips { get; set; }
        public int ActiveTrips { get; set; }
        public int TotalTracks { get; set; }
        public double TotalTrackDistanceKm { get; set; }
        public int TotalShops { get; set; }
        public int TotalGovernorates { get; set; }
        public int TotalAreas { get; set; }
        public int TripRequestsTotal { get; set; }
        public int TripRequestsApproved { get; set; }
        public int TripRequestsPending { get; set; }
        public int SubscriptionsTotal { get; set; }
        public int SubscriptionsActive { get; set; }
        public int RiderPackagesTotal { get; set; }
        public int ShopPackagesTotal { get; set; }
        public double TotalPaymentsRevenue { get; set; }
        public double TotalWalletBalance { get; set; }
        public double AvgTripCost { get; set; }

        public List<DashboardChartPoint> TripsByMonth { get; set; } = new();
        public List<DashboardChartPoint> TripsByType { get; set; } = new();
        public List<DashboardChartPoint> UsersByRole { get; set; } = new();
        public List<DashboardChartPoint> TripRequestStatus { get; set; } = new();
        public List<DashboardChartPoint> SubscriptionsByMonth { get; set; } = new();

        public List<DashboardRecentTrip> RecentTrips { get; set; } = new();
        public List<DashboardRecentRequest> RecentTripRequests { get; set; } = new();
        public List<DashboardRecentPayment> RecentPendingPayments { get; set; } = new();

        public int MyTrips { get; set; }
        public int MyActiveTrips { get; set; }
        public int MyPendingRequests { get; set; }
        public int MyApprovedRequests { get; set; }
        public int MySubscriptions { get; set; }

        public int PendingShopPackages { get; set; }
        public int PendingRiderPackages { get; set; }
        public int PendingSubscriptionTrips { get; set; }
        public double MyWalletBalance { get; set; }
        public double MyCommissionEarned { get; set; }
        public bool MyPointIsActive { get; set; }
        public string? PointName { get; set; }

        public string? CompanyName { get; set; }
        public int MyFreeTrips { get; set; }
    }
}
