using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;
using RideAboveClouds.RAC.Domain.Exceptions;

namespace RideAboveClouds.RAC.Domain
{
    public class ShopePachagePlan : BaseEntity
    {
        public string Name { get; private set; }
        public int DurationInDays { get; private set; }
        public double Price { get; private set; }
        public Guid ConfirmationCode { get; private set; }
        public bool IsActive { get; private set; }
        public ShopePachagePlan(
            string name,
            int durationInDays,
            double price,
            Guid confirmationCode,
            bool isActive)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Plan name cannot be empty.");

            if (durationInDays <= 0)
                throw new DomainException("Duration must be greater than 0.");

            if (price <= 0)
                throw new DomainException("Price must be greater than 0.");

            if (confirmationCode == Guid.Empty)
                throw new DomainException("Confirmation code cannot be empty.");

            Name = name.Trim();
            DurationInDays = durationInDays;
            Price = price;
            ConfirmationCode = confirmationCode;
            IsActive = isActive;
        }
    }
}
