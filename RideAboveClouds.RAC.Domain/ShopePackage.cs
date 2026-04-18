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
    public class ShopePackage : BaseEntity
    {
        public bool Status { get; private set; }
        public int DurationInDays { get; private set; }
        public double Price { get; private set; }
        public int ShopeId { get; private set; }
        [ForeignKey("ShopeId")]
        public Shope Shope { get; private set; }
        public int ShopePachagePlanId { get; private set; }
        [ForeignKey("ShopePachagePlanId")]
        public ShopePachagePlan ShopePachagePlan { get; private set; }
        public ShopePackage(
      bool status,
      int durationInDays,
      double price,
      int shopeId,
      Shope shope,
      int shopePachagePlanId,
      ShopePachagePlan shopePachagePlan)
        {
            if (durationInDays <= 0)
                throw new DomainException("Duration must be greater than 0.");

            if (price <= 0)
                throw new DomainException("Price must be greater than 0.");

            if (shopeId <= 0)
                throw new DomainException("ShopeId must be greater than 0.");

            if (shope is null)
                throw new DomainException("Shope cannot be null.");

            if (shope.Id != shopeId)
                throw new DomainException("ShopeId does not match Shope entity.");

            if (shopePachagePlanId <= 0)
                throw new DomainException("ShopePackagePlanId must be greater than 0.");

            if (shopePachagePlan is null)
                throw new DomainException("ShopePackagePlan cannot be null.");

            if (shopePachagePlan.Id != shopePachagePlanId)
                throw new DomainException("ShopePackagePlanId does not match entity.");

            Status = status;
            DurationInDays = durationInDays;
            Price = price;

            ShopeId = shopeId;
            Shope = shope;

            ShopePachagePlanId = shopePachagePlanId;
            ShopePachagePlan = shopePachagePlan;
        }
    }
}
