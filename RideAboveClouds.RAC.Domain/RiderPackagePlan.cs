using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;

namespace RideAboveClouds.RAC.Domain
{
    public class RiderPackagePlan : BaseEntity
    {
        public string Name { get; set; }
        public int DurationInDays { get; set; }
        public int TripNumber { get; set; }
        public double Price { get; set; }
        public Guid ConfirmationCode { get; set; }
        public bool IsActive { get; set; }
    }
}
