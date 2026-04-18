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
        public Shope Shope { get; set; }
        public int ShopePachagePlanId { get; private set; }
        [ForeignKey("ShopePachagePlanId")]
        public ShopePachagePlan ShopePachagePlan { get; set; }
        public ShopePackage(
              bool status,
              int durationInDays,
              double price,
              int shopeId,
              int shopePachagePlanId)
        {
            if (durationInDays <= 0)
                throw new NegativeException("Duration");

            if (price <= 0)
                throw new NegativeException("Price");

            if (shopeId <= 0)
                throw new NegativeException("Shope Id");

            if (shopePachagePlanId <= 0)
                throw new DomainException("ShopePackagePlanId must be greater than 0.");

            Status = status;
            DurationInDays = durationInDays;
            Price = price;

            ShopeId = shopeId;

            ShopePachagePlanId = shopePachagePlanId;
        }
    }
}
