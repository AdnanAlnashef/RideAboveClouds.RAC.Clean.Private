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
        public bool Status { get; set; }
        public int DurationInDays { get; set; }
        public double Price { get; set; }
        public int ShopeId { get; set; }
        [ForeignKey("ShopeId")]
        public Shope Shope { get; set; }
        public int ShopePachagePlanId { get; set; }
        [ForeignKey("ShopePachagePlanId")]
        public ShopePachagePlan ShopePachagePlan { get; set; }
    }
}
