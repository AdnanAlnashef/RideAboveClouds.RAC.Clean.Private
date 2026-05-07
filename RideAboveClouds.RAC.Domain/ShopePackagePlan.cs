using RideAboveClouds.RAC.Domain.Common;

namespace RideAboveClouds.RAC.Domain
{
    public class ShopePackagePlan : BaseEntity
    {
        public string Name { get; set; }
        public int DurationInDays { get; set; }
        public double Price { get; set; }
        public Guid ConfirmationCode { get; set; }
        public bool IsActive { get; set; }
    }
}
