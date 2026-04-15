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
        public string Name { get; private set; }
        public int DurationInDays { get; private set; }
        public int TripNumber { get; private set; }
        public double Price { get; private set; }
        public Guid ConfirmationCode { get; private set; }
        public bool IsActive { get; private set; }
        public RiderPackagePlan(string name , int durationInDays,int tripNumber,double price,Guid confirmationCode,
            bool isActive)
        {
            
        }
    }
}
