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
        public User Subscriber { get; private set; }
        public int TripId { get; private set; }
        [ForeignKey("TripId")]
        public Trip Trip { get; private set; }
        public SubscriptionTrip(
    bool status,
    PaymentMethod paymentMethod,
    int subscriberId,
    User subscriber,
    int tripId,
    Trip trip)
        {
            if (subscriberId <= 0)
                throw new DomainException("SubscriberId must be greater than 0.");

            if (subscriber is null)
                throw new DomainException("Subscriber cannot be null.");

            if (subscriber.Id != subscriberId)
                throw new DomainException("SubscriberId does not match User entity.");

            if (tripId <= 0)
                throw new DomainException("TripId must be greater than 0.");

            if (trip is null)
                throw new DomainException("Trip cannot be null.");

            if (trip.Id != tripId)
                throw new DomainException("TripId does not match Trip entity.");

            Status = status;
            PaymentMethod = paymentMethod;

            SubscriberId = subscriberId;
            Subscriber = subscriber;

            TripId = tripId;
            Trip = trip;
        }
    }
}
