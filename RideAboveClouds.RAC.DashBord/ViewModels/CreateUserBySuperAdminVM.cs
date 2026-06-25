using System.ComponentModel.DataAnnotations;
using RideAboveClouds.RAC.DashBord.Services.Base;

namespace RideAboveClouds.RAC.DashBord.ViewModels
{
    public class CreateUserBySuperAdminVM
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string NationalId { get; set; }
        public string PhoneNumber { get; set; }
        public IFormFile? PhotoUrl { get; set; }
        public int GovernorateId { get; set; }
        public int ExperianceYears { get; set; }
        public RegistrationTypeForSuperAdmin RegistrationType { get; set; }
        public bool IsActive { get; set; } = true;
        public bool Banned { get; set; } = false;
    }
}
