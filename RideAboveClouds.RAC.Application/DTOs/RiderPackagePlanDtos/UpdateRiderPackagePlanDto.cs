using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAboveClouds.RAC.Application.DTOs.RiderPackagePlanDtos
{
    public class UpdateRiderPackagePlanDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int DurationInDays { get; set; }
        public int TripNumber { get; set; }
        public double Price { get; set; }
        public Guid ConfirmationCode { get; set; }
        public bool IsActive { get; set; }
    }
}
