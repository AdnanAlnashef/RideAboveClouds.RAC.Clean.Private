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
        public User Subscriber { get; set; }
        public int TripId { get; private set; }
        [ForeignKey("TripId")]
        public Trip Trip { get; set; }
        public TripReview(
                int starsNumber,
                string? comment,
                int subscriberId,
                int tripId)
        {
            if (starsNumber < 1 || starsNumber > 5)
                throw new DomainException("Stars number must be between 1 and 5.");

            if (subscriberId <= 0)
                throw new NegativeException("Subscriber Id ");

            if (tripId <= 0)
                throw new NegativeException("Trip Id ");

            StarsNumber = starsNumber;

            Comment = string.IsNullOrWhiteSpace(comment)
                ? null
                : comment.Trim();

            SubscriberId = subscriberId;

            TripId = tripId;
        }
    }
}
