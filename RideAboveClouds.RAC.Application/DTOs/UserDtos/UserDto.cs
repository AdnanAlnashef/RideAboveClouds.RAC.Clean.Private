using RideAboveClouds.RAC.Application.DTOs.GovernorateDots;

namespace RideAboveClouds.RAC.Application.DTOs.UserDtos
{
    public class UserDto
    {
        public int Id { get; set; }
        public string ApplicationUserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string NationalId { get; set; }
        public int GovernorateId { get; set; }
        public string? PhotoUrl { get; set;}
        public bool IsActive { get; set; }
        public bool Banned { get; set; }
        public GovernorateDto Governorate { get; set; }
        public int ExperianceYears { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
    }
}
