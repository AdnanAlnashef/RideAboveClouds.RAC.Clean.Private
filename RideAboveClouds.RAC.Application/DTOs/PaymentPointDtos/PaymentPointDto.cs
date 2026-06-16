using RideAboveClouds.RAC.Application.DTOs.GovernorateDots;
using RideAboveClouds.RAC.Application.DTOs.UserDtos;

namespace RideAboveClouds.RAC.Application.DTOs.PaymentPointDtos
{
    public class PaymentPointDto
    {
        public int Id { get; set; }
        public string ChashPointName { get; set; }
        public double Longitude { get; set; }
        public double Latitude { get; set; }
        public double WalletBalance { get; set; }
        public double TotalCommissionEarned { get; set; }
        public double CommissionRate { get; set; }
        public string Address { get; set; }
        public bool IsActivePoint { get; set; }
        public int UserId { get; set; }
        public UserDto? User { get; set; }

    }
}
