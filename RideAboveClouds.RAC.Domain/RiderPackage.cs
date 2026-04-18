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
        public User Rider { get; private set; }
        public int RiderPackagePlanId { get; private set; }
        [ForeignKey("RiderPackagePlanId")]
        public RiderPackagePlan RiderPackagePlan { get; private set; }
        public RiderPackage(
     bool status,
     int durationInDays,
     int tripNumber,
     double price,
     int riderId,
     User rider,
     int riderPackagePlanId,
     RiderPackagePlan riderPackagePlan)
        {
            if (durationInDays <= 0)
                throw new DomainException("Duration must be greater than 0.");

            if (tripNumber < 0)
                throw new DomainException("Trip number cannot be negative.");

            if (price <= 0)
                throw new DomainException("Price must be greater than 0.");

            if (riderId <= 0)
                throw new DomainException("RiderId must be greater than 0.");

            if (rider is null)
                throw new DomainException("Rider cannot be null.");

            if (rider.Id != riderId)
                throw new DomainException("RiderId does not match Rider entity.");

            if (riderPackagePlanId <= 0)
                throw new DomainException("RiderPackagePlanId must be greater than 0.");

            if (riderPackagePlan is null)
                throw new DomainException("RiderPackagePlan cannot be null.");

            if (riderPackagePlan.Id != riderPackagePlanId)
                throw new DomainException("RiderPackagePlanId does not match entity.");

            Status = status;
            DurationInDays = durationInDays;
            TripNumber = tripNumber;
            Price = price;

            RiderId = riderId;
            Rider = rider;

            RiderPackagePlanId = riderPackagePlanId;
            RiderPackagePlan = riderPackagePlan;
        }
    }
}
