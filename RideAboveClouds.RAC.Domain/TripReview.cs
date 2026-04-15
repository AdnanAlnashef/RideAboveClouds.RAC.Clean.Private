using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;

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
        public TripReview(int starsNumber,string?comment,int subscriberId,User subscriber,int tripId,Trip trip)
        {
            
        }
    }
}
