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
        public bool Status { get; private set; }
        public PaymentMethod PaymentMethod { get; private set; }
        public int SubscriberId { get; private set; }
        [ForeignKey("SubscriberId")]
        public User Subscriber { get; private set; }
        public int TripId { get; private set; }
        [ForeignKey("TripId")]
        public Trip Trip { get; private set; }
        public SubscriptionTrip(bool status,PaymentMethod paymentMethod,int subscriberId,User subscriber,int tripId,
            Trip tripe)
        {
            
        }
    }
}
