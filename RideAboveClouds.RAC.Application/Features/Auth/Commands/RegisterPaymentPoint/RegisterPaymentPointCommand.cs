using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace RideAboveClouds.RAC.Application.Features.Auth.Commands.RegisterCashPoint
{
    public class RegisterPaymentPointCommand : IRequest<Unit>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string NationalId { get; set; }
        public string PhotoUrl { get; set; } = string.Empty;
        public int GovernorateId { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string PhoneNumber { get; set; }
        public double WalletBalance { get; set; }
        public double TotalCommissionEarned { get; set; }
        public double CommissionRate { get; set; }
        public string Address { get; set; }
    }
}
