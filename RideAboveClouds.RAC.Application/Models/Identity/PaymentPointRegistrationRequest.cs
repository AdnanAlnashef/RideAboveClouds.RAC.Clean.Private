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
        [Required]
        [Range(-90, 90)]
        public double Latitude { get; set; }
        [Required]
        [Range(-180, 180)]
        public double Longitude { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        [Required]
        public double WalletBalance { get; set; }
        [Required]
        public double TotalCommissionEarned { get; set; }
        [Required]
        public double CommissionRate { get; set; }
        [Required]
        [MaxLength(255)]
        public string Address { get; set; }
    }
}
