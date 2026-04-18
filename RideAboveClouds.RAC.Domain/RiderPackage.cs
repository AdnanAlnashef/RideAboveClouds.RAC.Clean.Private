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
    public class RiderPackage : BaseEntity
    {
        public bool Status { get; private set; }
        public int DurationInDays { get; private set; }
        public int TripNumber { get; private set; }
        public double Price { get; private set; }
        public int RiderId { get; private set; }
        [ForeignKey("RiderId")]
        public User Rider { get; set; }
        public int RiderPackagePlanId { get; private set; }
        [ForeignKey("RiderPackagePlanId")]
        public RiderPackagePlan RiderPackagePlan { get; set; }
        public RiderPackage(
             bool status,
             int durationInDays,
             int tripNumber,
             double price,
             int riderId,
             int riderPackagePlanId)
        {
            if (durationInDays <= 0)
                throw new NegativeException("Duration");

            if (tripNumber < 0)
                throw new DomainException("Trip number cannot be negative.");

            if (price <= 0)
                throw new NegativeException("Price");

            if (riderId <= 0)
                throw new NegativeException("Rider Id");

            if (riderPackagePlanId <= 0)
                throw new NegativeException("Rider Package Plan Id");

            Status = status;
            DurationInDays = durationInDays;
            TripNumber = tripNumber;
            Price = price;

            RiderId = riderId;

            RiderPackagePlanId = riderPackagePlanId;
        }
    }
}
