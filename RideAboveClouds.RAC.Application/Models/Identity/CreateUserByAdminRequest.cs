using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Application.Models.Identity.Enums;

namespace RideAboveClouds.RAC.Application.Models.Identity
{
    public class CreateUserBySuperAdminRequest : BaseRegistrationRequest
    {
        [Required]
        public RegistrationTypeForSuperAdmin RegistrationType { get; set; }
        [Required]
        public bool IsActive { get; set; } = true;
        [Required]
        public bool Banned { get; set; } = false;
    }
}
