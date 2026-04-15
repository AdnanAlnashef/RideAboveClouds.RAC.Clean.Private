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
        public bool Status { get; private set; }
        public int DurationInDays { get; private set; }
        public int TripNumber { get; private set; }
        public double Price { get; private set; }
        public int RiderId { get; private set; }
        [ForeignKey("RiderId")]
        public User Rider { get; private set; }
        public int RiderPackagePlanId { get; private set; }
        [ForeignKey("RiderPackagePlanId")]
        public RiderPackagePlan RiderPackagePlan { get; private set; }
        public RiderPackage(bool status,int durationInDays,int tripNumber,double price ,int riderId,User rider
            ,int riderPackagePlanId,RiderPackagePlan rederPackagePlan)
        {
            
        }
    }
}
