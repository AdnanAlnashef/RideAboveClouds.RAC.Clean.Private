namespace RideAboveClouds.RAC.Application.DTOs.DashboardDtos
{
    public class PaymentPointDashboardStatsDto
    {
        public string? PointName { get; set; }
        public int PendingShopPackages { get; set; }
        public int PendingRiderPackages { get; set; }
        public int PendingSubscriptionTrips { get; set; }
        public double MyWalletBalance { get; set; }
        public double MyCommissionEarned { get; set; }
        public bool MyPointIsActive { get; set; }
        public int RiderPackagesTotal { get; set; }
        public int ShopPackagesTotal { get; set; }
        public int SubscriptionsTotal { get; set; }
        public int SubscriptionsActive { get; set; }
        public List<DashboardRecentPaymentDto> RecentPendingPayments { get; set; } = new();
    }

    public class DashboardRecentPaymentDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public double Amount { get; set; }
        public string TypeI18nKey { get; set; } = string.Empty;
        public string DetailsUrl { get; set; } = string.Empty;
    }
}
