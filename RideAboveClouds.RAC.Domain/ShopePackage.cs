using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;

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
        public ShopePackage(bool status ,int durationInDays,double  price,int shopeId,Shope shope,
            int shopePachagePlanId,ShopePachagePlan shopePachagePlan)
        {
            
        }
    }
}
