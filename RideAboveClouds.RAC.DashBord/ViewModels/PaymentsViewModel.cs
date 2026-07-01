using System.Collections.Generic;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.ViewModels
{
    public class PaymentsViewModel
    {
        public ICollection<RiderPackageDto> RiderPackages { get; set; } = new List<RiderPackageDto>();
        public ICollection<ShopePackageDto> ShopPackages { get; set; } = new List<ShopePackageDto>();
        public ICollection<SubscriptionTripDto> TripSubscriptions { get; set; } = new List<SubscriptionTripDto>();
    }
}
