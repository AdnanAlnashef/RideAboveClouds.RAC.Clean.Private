
namespace RideAboveClouds.RAC.Application.DTOs.ShopePackagePlanDtos
{
    public class UpdateShopePackagePlanDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int DurationInDays { get; set; }
        public double Price { get; set; }
        public Guid ConfirmationCode { get; set; }
        public bool IsActive { get; set; }
    }
}
