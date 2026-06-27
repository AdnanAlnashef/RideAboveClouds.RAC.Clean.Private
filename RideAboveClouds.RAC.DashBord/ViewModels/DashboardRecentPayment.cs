namespace RideAboveClouds.RAC.DashBord.ViewModels
{
    public class DashboardRecentPayment
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public double Amount { get; set; }
        public string TypeI18nKey { get; set; } = string.Empty;
        public string DetailsUrl { get; set; } = string.Empty;
    }
}
