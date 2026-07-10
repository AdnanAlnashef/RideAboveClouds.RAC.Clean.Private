namespace RideAboveClouds.RAC.Application.DTOs.DashboardDtos
{
    public class AdminDashboardStatsDto
    {
        public int TotalRiders { get; set; }
        public int TotalSupervisors { get; set; }
        public int TotalAdmins { get; set; }
        public int TotalCompanies { get; set; }
        public int TotalPaymentPointUsers { get; set; }
        public int TotalUsers => TotalRiders + TotalSupervisors + TotalAdmins + TotalCompanies + TotalPaymentPointUsers;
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
        public List<DashboardRecentTripDto> RecentTrips { get; set; } = new();
        public List<DashboardRecentRequestDto> RecentTripRequests { get; set; } = new();
    }

    public class DashboardRecentTripDto
    {
        public int Id { get; set; }
        public string TripType { get; set; } = string.Empty;
        public DateTime DateTime { get; set; }
        public bool Status { get; set; }
        public int RangeRiders { get; set; }
        public double Cost { get; set; }
        public string TrackRoute { get; set; } = string.Empty;
    }

    public class DashboardRecentRequestDto
    {
        public int Id { get; set; }
        public bool Status { get; set; }
        public string TripType { get; set; } = string.Empty;
        public string AdminName { get; set; } = string.Empty;
    }
}
