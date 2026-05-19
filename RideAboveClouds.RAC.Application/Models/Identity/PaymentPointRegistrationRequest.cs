using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAboveClouds.RAC.Application.Models.Identity
{
    public class PaymentPointRegistrationRequest : BaseRegistrationRequest
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string PhoneNumber { get; set; }
        public double WalletBalance { get; set; }
        public double TotalCommissionEarned { get; set; }
        public double CommissionRate { get; set; }
        public string Address { get; set; }
        public string CashPointName { get; set; }
    }
}
