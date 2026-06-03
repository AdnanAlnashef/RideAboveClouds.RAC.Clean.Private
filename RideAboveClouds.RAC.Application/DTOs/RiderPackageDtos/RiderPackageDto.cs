using RideAboveClouds.RAC.Application.DTOs.RiderPackagePlanDtos;
using RideAboveClouds.RAC.Application.DTOs.UserDtos;

namespace RideAboveClouds.RAC.Application.DTOs.RiderPackageDtos
{
    public class RiderPackageDto
    {
        public int Id { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool Status { get; set; }
        public int DurationInDays { get; set; }
        public int TripNumber { get; set; }
        public double Price { get; set; }
        public int RiderId { get; set; }
        public int RiderPackagePlanId { get; set; }
        public UserDto Rider { get; set; }
        public RiderPackagePlanDto RiderPackagePlan { get; set; }
    }
}
