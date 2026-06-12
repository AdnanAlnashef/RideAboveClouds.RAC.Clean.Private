using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideAboveClouds.RAC.Application.Models.Identity
{
    public class CompanyRegistrationRequest : BaseRegistrationRequest
    {
        public string CompanyName { get; set; }
        public string EmailOfficial { get; set; }
        public string OfficialNumber { get; set; }
        public string Address { get; set; }
        public string TaxNumber { get; set; }
        public string CommercialRegistrationNumber { get; set; }
    }
}
