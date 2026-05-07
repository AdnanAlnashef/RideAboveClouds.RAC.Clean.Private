
namespace RideAboveClouds.RAC.Application.DTOs.ShopePackagePlanDtos
{
    public class CreateShopePackagePlanDto
    {
        public string Name { get; set; }
        public int DurationInDays { get; set; }
        public double Price { get; set; }
        public bool IsActive { get; set; }
    }
}
