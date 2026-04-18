using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;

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
        public PaymentPoint(string chashPointName,double longitude,double latitude,string phoneNumber ,double walletBalance,
            double totalCommissionEarned,double commissionRate,string address,bool isActive)
        {
            ChashPointName = chashPointName; Longitude = longitude;Latitude = latitude;PhoneNumber = phoneNumber;WalletBalance = walletBalance;
            TotalCommissionEarned = totalCommissionEarned;CommissionRate = commissionRate;
            Address = address;IsActive = isActive;
        }

    }
}
