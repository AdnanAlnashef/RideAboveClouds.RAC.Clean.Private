using RideAboveClouds.RAC.Application.DTOs.ShopeDtos;
using RideAboveClouds.RAC.Application.DTOs.ShopePackagePlanDtos;

namespace RideAboveClouds.RAC.Application.DTOs.ShopePackageDtos
{
    public class ShopePackageDto
    {
        public int Id { get; set; }
        public bool Status { get; set; }
        public int DurationInDays { get; set; }
        public double Price { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int ShopeId { get; set; }
        public ShopeDto Shope { get; set; }
        public int ShopePachagePlanId { get; set; }
        public ShopePackagePlanDto ShopePachagePlan { get; set; }
    }
}
