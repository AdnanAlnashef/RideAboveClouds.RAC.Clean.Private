using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RideAboveClouds.RAC.Domain.Common;

namespace RideAboveClouds.RAC.Domain
{
    public class SponsoringCompany : BaseEntity
    {
        public string CompanyName { get; set; }
        public string Address { get; set; }
        public string EmailOfficial { get; set; }
        public string OfficialNumber { get; set; }
        public string TaxNumber { get; set; }
        public string CommercialRegistrationNumber { get; set; }
        public int CompanyActorId { get; set; }
        [ForeignKey("CompanyActorId")]
        public User CompanyActor { get; set; }
    }
}
