namespace RideAboveClouds.RAC.DashBord.ViewModels
{
    public class DashboardRecentRequest
    {
        public int Id { get; set; }
        public bool Status { get; set; }
        public string TripType { get; set; } = string.Empty;
        public string AdminName { get; set; } = string.Empty;
    }
}
