using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;
using RideAboveClouds.RAC.Domain.Exceptions;

namespace RideAboveClouds.RAC.Domain
{
    public class TripReview : BaseEntity
    {
        public int StarsNumber { get; private set; }
        public string? Comment { get; private set; }
        public int SubscriberId { get; private set; }
        [ForeignKey("SubscriberId")]
        public User Subscriber { get; private set; }
        public int TripId { get; private set; }
        [ForeignKey("TripId")]
        public Trip Trip { get; private set; }
        public TripReview(
    int starsNumber,
    string? comment,
    int subscriberId,
    User subscriber,
    int tripId,
    Trip trip)
        {
            if (starsNumber < 1 || starsNumber > 5)
                throw new DomainException("Stars number must be between 1 and 5.");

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

            StarsNumber = starsNumber;

            Comment = string.IsNullOrWhiteSpace(comment)
                ? null
                : comment.Trim();

            SubscriberId = subscriberId;
            Subscriber = subscriber;

            TripId = tripId;
            Trip = trip;
        }
    }
}
