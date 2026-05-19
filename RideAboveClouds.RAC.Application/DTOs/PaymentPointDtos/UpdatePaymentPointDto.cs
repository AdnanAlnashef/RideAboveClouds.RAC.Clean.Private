
using RideAboveClouds.RAC.Application.DTOs.GovernorateDots;
using RideAboveClouds.RAC.Application.DTOs.UserDtos;

namespace RideAboveClouds.RAC.Application.DTOs.PaymentPointDtos
{
    public class UpdatePaymentPointDto
    {
        public int Id { get; set; }
        public string ApplicationUserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string? Password { get; set; }
        public string UserName { get; set; }
        public string NationalId { get; set; }
        public int GovernorateId { get; set; }
        public string? PhotoUrl { get; set; }
        public bool IsActive { get; set; }
        public bool Banned { get; set; }
        public GovernorateDto? Governorate { get; set; }
        public int ExperianceYears { get; set; }
        public string ChashPointName { get; set; }
        public double Longitude { get; set; }
        public double Latitude { get; set; }
        public string PhoneNumber { get; set; }
        public double WalletBalance { get; set; }
        public double TotalCommissionEarned { get; set; }
        public double CommissionRate { get; set; }
        public string Address { get; set; }
        public bool IsActivePoint { get; set; }
        public int UserId { get; set; }
        public UserDto? User { get; set; }
    }
}
