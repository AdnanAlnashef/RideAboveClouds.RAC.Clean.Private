using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace RideAboveClouds.RAC.Identity.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DisplayName { get; set; }
        public string NationalId { get; set; }
        public int GovernorateId { get; set; }
        public string? PhotoUrl { get; set; }
        public bool IsActive { get; set; } = false;
        public bool Banned { get; set; } = false;
    }
}
