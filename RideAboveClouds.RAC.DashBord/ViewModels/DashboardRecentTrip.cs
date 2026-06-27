namespace RideAboveClouds.RAC.DashBord.ViewModels
{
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
}
