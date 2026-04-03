using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Application.Models.Identity.Enums;

namespace RideAboveClouds.RAC.Application.Models.Identity
{
    public class RegistrationRequset : BaseRegistrationRequest
    {
        [Required]
        public RegistrationType RegistrationType { get; set; }
    }
}
