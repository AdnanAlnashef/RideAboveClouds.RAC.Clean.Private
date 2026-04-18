using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;
using RideAboveClouds.RAC.Domain.Enums;
using RideAboveClouds.RAC.Domain.Exceptions;

namespace RideAboveClouds.RAC.Domain
{
    public class SubscriptionTrip : BaseEntity
    {
        public bool Status { get; private set; }
        public PaymentMethod PaymentMethod { get; private set; }
        public int SubscriberId { get; private set; }
        [ForeignKey("SubscriberId")]
        public User Subscriber { get; set; }
        public int TripId { get; private set; }
        [ForeignKey("TripId")]
        public Trip Trip { get; set; }
        public SubscriptionTrip(
            bool status,
            PaymentMethod paymentMethod,
            int subscriberId,
            int tripId)
        {
            if (subscriberId <= 0)
                throw new NegativeException("Subscriber Id");

            if (tripId <= 0)
                throw new NegativeException("Trip Id");

            Status = status;
            PaymentMethod = paymentMethod;

            SubscriberId = subscriberId;

            TripId = tripId;
        }
    }
}
