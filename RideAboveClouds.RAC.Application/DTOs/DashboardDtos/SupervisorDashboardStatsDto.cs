namespace RideAboveClouds.RAC.Application.DTOs.DashboardDtos
{
    public class SupervisorDashboardStatsDto
    {
        public int MyTrips { get; set; }
        public int MyActiveTrips { get; set; }
        public int MyPendingRequests { get; set; }
        public int MyApprovedRequests { get; set; }
        public int MySubscriptions { get; set; }
        public int TotalTracks { get; set; }
        public double TotalTrackDistanceKm { get; set; }
        public int TripRequestsTotal { get; set; }
        public int TripRequestsPending { get; set; }
        public int TripRequestsApproved { get; set; }
        public int SubscriptionsTotal { get; set; }
        public int SubscriptionsActive { get; set; }
        public List<DashboardRecentTripDto> RecentTrips { get; set; } = new();
        public List<DashboardRecentRequestDto> RecentTripRequests { get; set; } = new();
    }
}
