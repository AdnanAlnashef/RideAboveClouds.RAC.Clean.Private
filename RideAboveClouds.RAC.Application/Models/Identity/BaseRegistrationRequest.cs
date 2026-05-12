using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace RideAboveClouds.RAC.Application.Models.Identity
{
    public class BaseRegistrationRequest
    {
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string DisplayName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [MinLength(4)]
        public string UserName { get; set; }
        [Required]
        [MinLength(8)]
        public string Password { get; set; }
        [Required]
        [StringLength(11, MinimumLength = 6, ErrorMessage = "The national Id number must consist of 11 digits.")]
        public string NationalId { get; set; }
        public string? PhotoUrl { get; set; }
        [Required]
        public int GovernorateId { get; set; }
        public int ExperianceYears { get; set; }
    }
}
