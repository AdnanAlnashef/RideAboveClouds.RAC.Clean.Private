using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;
using RideAboveClouds.RAC.Domain.Exceptions;

namespace RideAboveClouds.RAC.Domain
{
    public class PaymentPoint : BaseEntity
    {
        public string ChashPointName { get; private set; }
        public double Longitude { get; private set; }
        public double Latitude { get; private set; }
        public string PhoneNumber { get; private set; }
        public double WalletBalance { get; private set; }
        public double TotalCommissionEarned { get; private set; }
        public double CommissionRate { get; private set; }
        public string Address { get; private set; }
        public bool IsActive { get; private set; }
        public PaymentPoint(
            string chashPointName,
            double longitude,
            double latitude,
            string phoneNumber,
            double walletBalance,
            double totalCommissionEarned,
            double commissionRate,
            string address,
            bool isActive)
        {
            if (string.IsNullOrWhiteSpace(chashPointName))
                throw new DomainException("Cash point name cannot be empty.");

            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new DomainException("Phone number cannot be empty.");

            if (string.IsNullOrWhiteSpace(address))
                throw new DomainException("Address cannot be empty.");

            if (longitude < -180 || longitude > 180)
                throw new DomainException("Longitude must be between -180 and 180.");

            if (latitude < -90 || latitude > 90)
                throw new DomainException("Latitude must be between -90 and 90.");

            if (walletBalance < 0)
                throw new DomainException("Wallet balance cannot be negative.");

            if (totalCommissionEarned < 0)
                throw new DomainException("Total commission cannot be negative.");

            if (commissionRate < 0 || commissionRate > 100)
                throw new DomainException("Commission rate must be between 0 and 100.");

            ChashPointName = chashPointName.Trim();
            Longitude = longitude;
            Latitude = latitude;
            PhoneNumber = phoneNumber.Trim();
            WalletBalance = walletBalance;
            TotalCommissionEarned = totalCommissionEarned;
            CommissionRate = commissionRate;
            Address = address.Trim();
            IsActive = isActive;
        }

    }
}
