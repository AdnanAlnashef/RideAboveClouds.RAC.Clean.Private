using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;
using RideAboveClouds.RAC.Domain.Enums;

namespace RideAboveClouds.RAC.Domain
{
    public class SubscriptionTrip : BaseEntity
    {
        public bool Status { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public int SubscriberId { get; set; }
        [ForeignKey("SubscriberId")]
        public User Subscriber { get; set; }
        public int TripId { get; set; }
        [ForeignKey("TripId")]
        public Trip Trip { get; set; }
    }
}
