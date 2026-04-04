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
        public int StarsNumber { get; set; }
        public string? Comment { get; set; }
        public int SubscriberId { get; set; }
        [ForeignKey("SubscriberId")]
        public User Subscriber { get; set; }
        public int TripId { get; set; }
        [ForeignKey("TripId")]
        public Trip Trip { get; set; }
    }
}
