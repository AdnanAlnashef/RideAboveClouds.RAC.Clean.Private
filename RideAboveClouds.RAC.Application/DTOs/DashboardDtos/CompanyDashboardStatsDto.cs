namespace RideAboveClouds.RAC.Application.DTOs.DashboardDtos
{
    public class CompanyDashboardStatsDto
    {
        public string? CompanyName { get; set; }
        public int MyTrips { get; set; }
        public int MyFreeTrips { get; set; }
        public int MyActiveTrips { get; set; }
        public int MyPendingRequests { get; set; }
        public int MyApprovedRequests { get; set; }
        public int TripRequestsTotal { get; set; }
        public int TripRequestsPending { get; set; }
        public int TripRequestsApproved { get; set; }
        public double AvgTripCost { get; set; }
        public List<DashboardRecentTripDto> RecentTrips { get; set; } = new();
        public List<DashboardRecentRequestDto> RecentTripRequests { get; set; } = new();
    }
}
