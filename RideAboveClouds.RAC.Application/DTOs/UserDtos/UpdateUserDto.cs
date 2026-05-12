using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace RideAboveClouds.RAC.Application.DTOs.UserDtos
{
    public class UpdateUserDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string NationalId { get; set; }
        public string Password { get; set; }
        public int GovernorateId { get; set; }
        public string? PhotoUrl { get; set; }
        public string PhoneNumber { get; set; }
        public int ExperianceYears { get; set; }
    }
}
