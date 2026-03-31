using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAboveClouds.RAC.Application.Models.Identity
{
    public class UserDto
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string NationalId { get; set; }
        public int GovernorateId { get; set; }
        public string PhotoUrl { get; set; }
        public bool IsActive { get; set; }
        public bool Banned { get; set; }
    }
}
