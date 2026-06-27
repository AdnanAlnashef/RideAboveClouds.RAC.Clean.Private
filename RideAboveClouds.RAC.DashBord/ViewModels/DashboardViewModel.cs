namespace RideAboveClouds.RAC.DashBord.ViewModels
{
    public class DashboardViewModel
    {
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
    }

    public class DashboardChartPoint
    {
        public string Label { get; set; } = string.Empty;
        public string I18nKey { get; set; } = string.Empty;
        public double Value { get; set; }
    }

    public class DashboardRecentTrip
    {
        public int Id { get; set; }
        public string TripType { get; set; } = string.Empty;
        public DateTimeOffset DateTime { get; set; }
        public bool Status { get; set; }
        public int RangeRiders { get; set; }
        public double Cost { get; set; }
        public string TrackRoute { get; set; } = string.Empty;
    }

    public class DashboardRecentRequest
    {
        public int Id { get; set; }
        public bool Status { get; set; }
        public string TripType { get; set; } = string.Empty;
        public string AdminName { get; set; } = string.Empty;
    }
}
