using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using RideAboveClouds.RAC.Application.Models.Identity.Enums;

namespace RideAboveClouds.RAC.Application.Features.User.Commands.CreateUserBySuperAdmin
{
    public class CreateUserBySuperAdminCommand : IRequest<string>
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
        public RegistrationTypeForSuperAdmin RegistrationType { get; set; }
        public bool IsActive { get; set; }
        public bool Banned { get; set; }
        public int ExperianceYears { get; set; }
    }
}
