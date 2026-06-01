using System.ComponentModel.DataAnnotations.Schema;
using RideAboveClouds.RAC.Domain.Common;

namespace RideAboveClouds.RAC.Domain
{
    public class SubscriptionTrip : BaseEntity
    {
        public bool Status { get; set; }
        public int SubscriberId { get; set; }
        [ForeignKey("SubscriberId")]
        public User Subscriber { get; set; }
        public int TripId { get; set; }
        [ForeignKey("TripId")]
        public Trip Trip { get; set; }
    }
}
