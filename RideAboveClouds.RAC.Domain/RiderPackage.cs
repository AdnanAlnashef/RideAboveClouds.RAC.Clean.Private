using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;

namespace RideAboveClouds.RAC.Domain
{
    public class RiderPackage : BaseEntity
    {
        public bool Status { get; set; }
        public int DurationInDays { get; set; }
        public int TripNumber { get; set; }
        public double Price { get; set; }
        public int RiderId { get; set; }
        [ForeignKey("RiderId")]
        public User Rider { get; set; }
        public int RiderPackagePlanId { get; set; }
        [ForeignKey("RiderPackagePlanId")]
        public RiderPackagePlan RiderPackagePlan { get; set; }
    }
}
